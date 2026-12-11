#!/usr/bin/env node
/**
 * Dependency quarantine gate.
 *
 * Refuses third-party NuGet packages that were published inside a quarantine
 * window, so a freshly compromised release has to sit on nuget.org for a while
 * before it can enter this repository's dependency tree.
 *
 * Reads what restore resolved rather than the manifests. The repository commits
 * no NuGet lockfile, so the exact set is each solution project's
 * `obj/project.assets.json`, which `dotnet restore` writes: every package and
 * version restore chose, transitive ones included. Run the gate after restore
 * and before build, so a package's build targets never run before it is
 * cleared. The pinned .NET tools in `docs/.config/dotnet-tools.json` are
 * checked as well.
 *
 * - A `package` entry is checked against the publish time nuget.org records for
 *   that exact version (the registration leaf's `published`).
 * - A `project` entry is a project reference: first-party code in this
 *   checkout, never published, so it is skipped without a request.
 * - A restore that names an http feed other than nuget.org fails the gate,
 *   because a package from that feed cannot be dated here. A local folder
 *   source is not a registry; a package it supplies is still dated against
 *   nuget.org by id and version.
 *
 * Young packages are compared with a clean restore of the exact Git base,
 * using only nuget.org. Each candidate must replace an affected version in
 * the same project and target framework. An unchanged young version is admitted only when
 * the base resolved it and directly pinned it through central package
 * management somewhere in the solution. Re-resolving the same transitive
 * version twice is insufficient evidence that it was already pinned. A fix
 * can also admit the minimum versions its restored dependencies require, if
 * OSV reports no active advisory for them. Dependencies of an unchanged pin
 * additionally need to have resolved at the same version on the base.
 *
 * Local tools use the same advisory checks, comparing their current and
 * committed base manifests. Early admission requires nuget.org to be the only
 * source for every candidate restore graph. Versions compare by NuGet equality.
 *
 * An unchanged pin needs no advisory query. A security exception requires
 * affirmative evidence that the candidate fixes the versions it replaces.
 * OSV must hold at least one active advisory that names this package
 * and contains a replaced version (a record without `affected` is completed from
 * `/v1/vulns/{id}` and validated like a query record; withdrawn ones are
 * dropped); for every such advisory, the `fixed` event that closes the interval
 * containing the replaced version exists and sits at or below the candidate, an
 * open interval or one closed by `last_affected` or `limit` is no evidence, and
 * the candidate lies outside every range and `versions` list of every entry for
 * the package; and OSV holds no active advisory for the candidate. Entries with
 * no `package`, or for another package or ecosystem, are ignored. `versions`
 * values compare by NuGet equality. An advisory is unresolved, and the tool
 * keeps the ordinary window, when a SEMVER or ECOSYSTEM range has an event NuGet
 * cannot parse or no `introduced`, a `versions` value does not parse, or an
 * entry for the package has no range of those types (GIT only) and no `versions`
 * list; a GIT-only entry with a `versions` list that omits the replaced version
 * does not apply, and one that names it gives no fix evidence. A GIT range beside
 * a SEMVER or ECOSYSTEM range in one entry is skipped. A new tool, an unreadable
 * base, a missing base or an advisory source that cannot answer, or answers a
 * shape other than the documented one, keeps the ordinary window. OSV is asked
 * only about entries inside the window. Each fix prints its advisory ids and
 * the versions that close those advisories.
 *
 * With no base ref given, the gate takes its base from the GitHub Actions event
 * file at `GITHUB_EVENT_PATH`: `pull_request.base.sha` for a pull request,
 * `before` for a push (an all-zero sha, a new branch, names no base). A manual
 * workflow uses the checked-out commit's first parent. The base is never a
 * moving branch tip. When the checkout lacks it, fetch tries `git fetch --no-tags --depth=1 origin <sha>`; a commit
 * that still cannot be read is no base. A shallow clone cannot compute a merge
 * base, so a discovered base is compared as itself. A given base ref is
 * compared at its merge base with HEAD; when history cannot produce one there
 * is no base. A base that cannot be found admits nothing, and the gate says so
 * in one line.
 *
 * Fails closed: a registry that cannot be read, a version with no publish time
 * (nuget.org gives an unlisted version none), or an unexpected restore graph is
 * a failure, never a silent pass. Every request has a timeout and the whole run
 * has an overall bound, so a registry that accepts connections and never
 * answers cannot hang the job.
 *
 * Usage:
 *
 *     node scripts/check-dependency-age.mjs [--days=N] [--assets=PATH,PATH,...]
 *     [--tool-manifest=PATH,PATH,...] [--registration=URL]
 *     [--base-ref=REF] [--advisory-api=URL]
 *
 * Each flag also has an environment form, which is what the tests use:
 * `EZCLASSIFY_DEPENDENCY_AGE_DAYS`, `EZCLASSIFY_DEPENDENCY_AGE_ASSETS`,
 * `EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS` (both comma-separated), and
 * `EZCLASSIFY_DEPENDENCY_AGE_NUGET_REGISTRATION` (the registration base asked
 * for publish times), `EZCLASSIFY_DEPENDENCY_AGE_BASE_REF` (the pull
 * request's base commit; `BASE_SHA` is used when it is absent), and
 * `EZCLASSIFY_DEPENDENCY_AGE_ADVISORY_API` (the OSV endpoint).
 * `EZCLASSIFY_DEPENDENCY_AGE_OVERALL_TIMEOUT_MS` shortens the overall bound.
 *
 * @module
 */
import { execFileSync } from 'node:child_process';
import { existsSync, mkdtempSync, mkdirSync, readFileSync, realpathSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { basename, dirname, isAbsolute, relative, resolve, sep } from 'node:path';
import { fileURLToPath } from 'node:url';
import { compareNuGetVersions, parseNuGetVersion } from './nuget-version.mjs';

/**
 * Default quarantine window. A week is long enough that a malicious release has
 * usually been reported and pulled, and short enough that ordinary upgrades are
 * not held up for a sprint. Dependabot's cooldown matches it.
 */
const DEFAULT_QUARANTINE_DAYS = 7;

const MILLISECONDS_PER_DAY = 86_400_000;

/**
 * How long one publish-time request may take. A required check must fail on a
 * registry that accepts the connection and never answers, not hang the job.
 */
const REQUEST_TIMEOUT_MS = 20_000;

/** Upper bound on the whole run; anything unchecked when it passes fails. */
const DEFAULT_OVERALL_TIMEOUT_MS = 5 * 60_000;

/** Requests in flight at once. */
const CONCURRENCY = 4;

/**
 * nuget.org's registration hive that lists every package, SemVer 2.0.0 ones
 * included; its leaf for one version records when it was published. The
 * SemVer 1.0.0 hive answers 404 for a SemVer 2.0.0 version. This hive serves
 * every document gzip-encoded, which fetch decodes from Content-Encoding.
 */
const DEFAULT_REGISTRATION = 'https://api.nuget.org/v3/registration5-gz-semver2';

/** The feed restore uses by default, and the only http feed this gate can date. */
const NUGET_ORG_FEED = 'https://api.nuget.org/v3/index.json';

/** The OSV API, which answers which advisories affect one exact version. */
const DEFAULT_ADVISORY_API = 'https://api.osv.dev';

/** OSV's name for the NuGet ecosystem. */
const OSV_ECOSYSTEM = 'NuGet';

/** Pages of advisories read for one version before the answer is called malformed. */
const MAX_ADVISORY_PAGES = 10;

/**
 * Sent with every request. Names the tool and where it lives, nothing about the
 * person or machine running it.
 */
const USER_AGENT =
    'ezclassify-dependency-age-check (+https://github.com/ezclassify/sdk-dotnet)';

const repositoryRoot = resolve(dirname(fileURLToPath(import.meta.url)), '..');

const SOLUTION = 'EzClassify.sln';

const DEFAULT_TOOL_MANIFESTS = ['docs/.config/dotnet-tools.json'];

const USAGE =
    'Usage: check-dependency-age.mjs [--days=N] [--assets=PATH,PATH,...] [--tool-manifest=PATH,PATH,...] [--registration=URL] [--base-ref=REF] [--advisory-api=URL]';

function parseArguments(argv) {
    const options = {};
    for (const argument of argv) {
        const match = /^--(days|assets|tool-manifest|registration|base-ref|advisory-api)=(.+)$/.exec(argument);
        if (!match) {
            throw new Error(`Unrecognized argument "${argument}". ${USAGE}`);
        }
        options[match[1]] = match[2];
    }
    return options;
}

function resolveQuarantineDays(options) {
    const raw =
        options.days ??
        process.env.EZCLASSIFY_DEPENDENCY_AGE_DAYS ??
        String(DEFAULT_QUARANTINE_DAYS);
    const days = Number(raw);
    if (!Number.isFinite(days) || days < 0) {
        throw new Error(
            `Quarantine window must be a non-negative number of days, got "${raw}".`,
        );
    }
    return days;
}

function resolveOverallTimeout() {
    const raw = process.env.EZCLASSIFY_DEPENDENCY_AGE_OVERALL_TIMEOUT_MS;
    if (raw === undefined) return DEFAULT_OVERALL_TIMEOUT_MS;
    const value = Number(raw);
    if (!Number.isInteger(value) || value <= 0) {
        throw new Error(
            `EZCLASSIFY_DEPENDENCY_AGE_OVERALL_TIMEOUT_MS must be a positive integer, got "${raw}".`,
        );
    }
    return value;
}

function splitPaths(raw) {
    return raw
        .split(',')
        .map((entry) => entry.trim())
        .filter(Boolean)
        .map((path) => resolve(path));
}

/**
 * The restore graphs to read: the flag or environment list, otherwise one
 * `obj/project.assets.json` per project the solution lists.
 */
function solutionAssetsPaths(root) {
    const solution = readRequired(resolve(root, SOLUTION));
    const projects = [...solution.matchAll(/^Project\("[^"]*"\)\s*=\s*"[^"]*",\s*"([^"]+\.csproj)"/gm)]
        .map((match) => match[1].replace(/\\/g, '/'));
    if (projects.length === 0) {
        throw new Error(`${SOLUTION} lists no C# projects; cannot find the restore graphs.`);
    }
    return projects.map((project) =>
        resolve(root, dirname(project), 'obj/project.assets.json'),
    );
}

function resolveAssetsPaths(options) {
    const raw = options.assets ?? process.env.EZCLASSIFY_DEPENDENCY_AGE_ASSETS;
    return raw ? splitPaths(raw) : solutionAssetsPaths(repositoryRoot);
}

function resolveToolManifests(options) {
    const raw =
        options['tool-manifest'] ?? process.env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS;
    if (raw) return splitPaths(raw);
    return DEFAULT_TOOL_MANIFESTS.map((path) => resolve(repositoryRoot, path));
}

function resolveRegistration(options) {
    const raw =
        options.registration ??
        process.env.EZCLASSIFY_DEPENDENCY_AGE_NUGET_REGISTRATION ??
        DEFAULT_REGISTRATION;
    return raw.replace(/\/+$/, '');
}

function resolveAdvisoryApi(options) {
    const raw =
        options['advisory-api'] ??
        process.env.EZCLASSIFY_DEPENDENCY_AGE_ADVISORY_API ??
        DEFAULT_ADVISORY_API;
    return raw.replace(/\/+$/, '');
}

function resolveBaseRef(options) {
    return options['base-ref'] ?? process.env.EZCLASSIFY_DEPENDENCY_AGE_BASE_REF ?? process.env.BASE_SHA;
}

function readRequired(path, hint = '') {
    if (!existsSync(path)) {
        throw new Error(`Dependency quarantine: ${path} does not exist.${hint}`);
    }
    return readFileSync(path, 'utf8');
}

function readJson(path, hint) {
    const text = readRequired(path, hint);
    try {
        return JSON.parse(text);
    } catch (cause) {
        throw new Error(
            `Dependency quarantine: ${path} is not valid JSON: ${cause instanceof Error ? cause.message : String(cause)}`,
        );
    }
}

function displayPath(path) {
    return relative(repositoryRoot, path) || path;
}

/**
 * Collect the packages every restore graph resolved, keyed by lowercase
 * `id@version` so a package two projects share is checked once and a package
 * resolved at two versions is checked at both.
 */
function collectRestoredPackages(assetsPaths, root = repositoryRoot) {
    const packages = new Map();
    const refused = [];
    const targetsByGraph = new Map();
    const directPins = new Map();
    let projectReferences = 0;
    let publicFeedOnly = true;
    for (const path of assetsPaths) {
        const where = displayPath(path);
        const assets = readJson(path, ' Run `dotnet restore EzClassify.sln` first.');
        if (!assets.libraries || typeof assets.libraries !== 'object') {
            throw new Error(`${where} has no "libraries" section; is it a project.assets.json?`);
        }
        const sources = Object.keys(assets.project?.restore?.sources ?? {});
        if (sources.length === 0) publicFeedOnly = false;
        for (const source of sources) {
            if (!/^https?:\/\//i.test(source)) {
                publicFeedOnly = false;
                continue;
            }
            if (source.replace(/\/+$/, '').toLowerCase() === NUGET_ORG_FEED) continue;
            publicFeedOnly = false;
            refused.push({
                entry: { id: source, version: '', where },
                reason: `${where} was restored with ${source}, a feed this gate cannot date`,
            });
        }
        for (const [key, library] of Object.entries(assets.libraries)) {
            const slash = key.indexOf('/');
            if (slash <= 0 || slash === key.length - 1) {
                throw new Error(`${where} has a library "${key}" that is not an id/version pair.`);
            }
            const id = key.slice(0, slash);
            const version = key.slice(slash + 1);
            if (library?.type === 'project') {
                projectReferences += 1;
                continue;
            }
            if (library?.type !== 'package') {
                refused.push({
                    entry: { id, version, where },
                    reason: `${where} lists it as a "${library?.type}" library, which this gate does not know how to date`,
                });
                continue;
            }
            addPackage(packages, { id, version, where, source: path });
        }
        const project = restoreProjectPath(assets.project?.restore?.projectPath, root);
        targetsByGraph.set(path, { project, targets: collectRestoreTargets(assets, directPins) });
    }
    return { packages, refused, projectReferences, publicFeedOnly, targetsByGraph, directPins };
}

function restoreProjectPath(path, root) {
    if (typeof path !== 'string' || !isAbsolute(path) || !path.endsWith('.csproj')) return null;
    try {
        const project = relative(realpathSync(root), realpathSync(path));
        return isAbsolute(project) || project.startsWith(`..${sep}`) ? null : project;
    } catch {
        return null;
    }
}

function collectRestoreTargets(assets, directPins) {
    const targets = new Map();
    for (const [target, libraries] of Object.entries(assets.targets ?? {})) {
        const versions = new Map();
        const requirements = new Map();
        const resolved = new Map();
        for (const [key, library] of Object.entries(libraries)) {
            if (library?.type !== 'package' || assets.libraries[key]?.type !== 'package') continue;
            const [id, version] = key.toLowerCase().split('/');
            resolved.set(id, { version, library });
            addVersion(versions, id, version);
        }
        for (const [id, { version, library }] of resolved) {
            const key = `${id}@${version}`;
            if (!requirements.has(key)) requirements.set(key, new Set());
            for (const [name, range] of Object.entries(library.dependencies ?? {})) {
                const dependency = name.toLowerCase();
                const minimum = minimumVersion(range);
                const installed = resolved.get(dependency)?.version;
                if (minimum && installed && sameVersion(minimum, installed)) {
                    requirements.get(key).add(`${dependency}@${installed}`);
                }
            }
        }
        const framework = assets.project?.frameworks?.[target.split('/')[0]];
        for (const [name, dependency] of Object.entries(framework?.dependencies ?? {})) {
            // A central lower bound is evidence only when NuGet used it in this target.
            if (dependency?.target !== 'Package' || dependency.versionCentrallyManaged !== true) continue;
            const minimum = minimumVersion(dependency.version);
            const installed = resolved.get(name.toLowerCase())?.version;
            if (minimum && installed && sameVersion(minimum, installed)) {
                addVersion(directPins, name, installed);
            }
        }
        targets.set(target, { versions, requirements });
    }
    return targets;
}

/** The inclusive lower bound NuGet writes as a version or as a version range. */
function minimumVersion(range) {
    if (typeof range !== 'string') return null;
    const version = /^\[([^,\]]+)(?:,.*[)\]]|\])$/.exec(range)?.[1].trim() ?? range;
    return parseNuGetVersion(version) === null ? null : version;
}

/** Add the exact tool versions the tool manifests pin. */
function collectTools(manifestPaths, packages) {
    let tools = 0;
    for (const path of manifestPaths) {
        const where = displayPath(path);
        const manifest = readJson(path);
        for (const [id, tool] of Object.entries(manifest.tools ?? {})) {
            if (typeof tool?.version !== 'string' || tool.version === '') {
                throw new Error(`${where} pins no version for the tool ${id}.`);
            }
            tools += 1;
            addPackage(packages, { id, version: tool.version, where, source: path });
        }
    }
    return tools;
}

function addVersion(versions, id, version) {
    const key = id.toLowerCase();
    if (!versions.has(key)) versions.set(key, new Set());
    versions.get(key).add(version.toLowerCase());
}

function packageKey({ id, version }) {
    return `${id.toLowerCase()}@${version.toLowerCase()}`;
}

function addPackage(packages, entry) {
    const key = packageKey(entry);
    const known = packages.get(key);
    if (known === undefined) packages.set(key, { ...entry, sources: new Set([entry.source]) });
    else known.sources.add(entry.source);
}

/**
 * GET a JSON document (POST when `body` is given) with the per-request timeout
 * and the run's overall bound. Any failure is thrown with a message naming the
 * package.
 */
async function fetchJson(url, what, deadline, body) {
    let response;
    try {
        response = await fetch(url, {
            ...(body === undefined ? {} : { method: 'POST', body: JSON.stringify(body) }),
            headers: {
                accept: 'application/json',
                'user-agent': USER_AGENT,
                ...(body === undefined ? {} : { 'content-type': 'application/json' }),
            },
            signal: AbortSignal.any([AbortSignal.timeout(REQUEST_TIMEOUT_MS), deadline]),
        });
    } catch (cause) {
        throw new Error(
            `could not reach ${new URL(url).origin} for ${what}: ${cause instanceof Error ? cause.message : String(cause)}`,
        );
    }
    if (!response.ok) {
        throw new Error(`${new URL(url).origin} answered ${response.status} for ${what}`);
    }
    try {
        return await response.json();
    } catch (cause) {
        throw new Error(
            `${new URL(url).origin} sent an unreadable answer for ${what}: ${cause instanceof Error ? cause.message : String(cause)}`,
        );
    }
}

/**
 * The publish time nuget.org records for one package version. An unlisted
 * version keeps its registration leaf but carries a placeholder date, so it
 * counts as having no publish time.
 */
async function fetchPublishTime(registration, entry, deadline) {
    const what = `${entry.id}@${entry.version}`;
    const leaf = await fetchJson(
        `${registration}/${encodeURIComponent(entry.id.toLowerCase())}/${encodeURIComponent(entry.version.toLowerCase())}.json`,
        what,
        deadline,
    );
    if (leaf?.listed === false) {
        throw new Error(`${what} is unlisted, so the registry gives it no publish time`);
    }
    if (typeof leaf?.published !== 'string') {
        throw new Error(`the registry reports no publish time for ${what}`);
    }
    return leaf.published;
}

/**
 * Read one OSV advisory list: the records OSV holds against one exact version,
 * withdrawn ones left out. The answer is validated as the documented envelope,
 * and anything else (a wrong shape, a malformed continuation token, more pages
 * than `MAX_ADVISORY_PAGES`) throws, so a broken or partial source can never read
 * as "no advisories". A record with no `affected` list is replaced by its
 * `GET /v1/vulns/{id}` record when `complete` is set; that record needs the
 * requested id, an `affected` list and its own withdrawal status.
 */
async function fetchAdvisories(advisoryApi, entry, version, deadline, complete) {
    const what = `advisories for ${entry.id}@${version}`;
    const malformed = (detail) => new Error(`${advisoryApi} sent a malformed answer for ${what}: ${detail}`);
    const records = [];
    let pageToken;
    for (let page = 0; page < MAX_ADVISORY_PAGES; page += 1) {
        const document = await fetchJson(`${advisoryApi}/v1/query`, what, deadline, {
            version,
            package: { name: entry.id, ecosystem: OSV_ECOSYSTEM },
            ...(pageToken === undefined ? {} : { page_token: pageToken }),
        });
        if (!isPlainObject(document)) throw malformed('the body is not an object');
        if (Object.keys(document).some((key) => key !== 'vulns' && key !== 'next_page_token')) {
            throw malformed('the body contains unrecognized fields');
        }
        if (document.vulns !== undefined && !Array.isArray(document.vulns)) throw malformed('vulns is not an array');
        for (const vuln of document.vulns ?? []) {
            if (!isPlainObject(vuln) || typeof vuln.id !== 'string' || vuln.id === '') {
                throw malformed('an advisory has no string id');
            }
            records.push(vuln);
        }
        const token = document.next_page_token;
        if (token === undefined) {
            const active = [];
            for (const record of records) {
                if (isWithdrawn(record, malformed)) continue;
                validateAffected(record, malformed);
                if (record.affected !== undefined || !complete) {
                    active.push(record);
                    continue;
                }
                // The detailed record is validated as strictly as a query record
                // and its own withdrawal status decides.
                const detail = await fetchAdvisoryRecord(advisoryApi, record.id, deadline);
                if (detail.affected === undefined) throw malformed(`${record.id} has no affected list`);
                validateAffected(detail, malformed);
                if (!isWithdrawn(detail, malformed)) active.push(detail);
            }
            return active;
        }
        if (typeof token !== 'string' || token === '') throw malformed('next_page_token is not a non-empty string');
        pageToken = token;
    }
    throw new Error(`${advisoryApi} sent more than ${MAX_ADVISORY_PAGES} pages for ${what}, so the list is incomplete`);
}

/** `affected`, when present, is a list of objects. */
function validateAffected(record, malformed) {
    if (record.affected !== undefined && (!Array.isArray(record.affected) || !record.affected.every(isPlainObject))) {
        throw malformed(`${record.id} has a malformed affected list`);
    }
}

function isPlainObject(value) {
    return typeof value === 'object' && value !== null && !Array.isArray(value);
}

/** True for a withdrawn record; a `withdrawn` that is not a string is malformed. */
function isWithdrawn(record, malformed) {
    if (record.withdrawn === undefined) return false;
    if (typeof record.withdrawn !== 'string') throw malformed(`${record.id} has a malformed withdrawn time`);
    return true;
}

/** One full record from `GET /v1/vulns/{id}`. */
async function fetchAdvisoryRecord(advisoryApi, id, deadline) {
    const record = await fetchJson(`${advisoryApi}/v1/vulns/${encodeURIComponent(id)}`, `advisory ${id}`, deadline);
    if (!isPlainObject(record) || record.id !== id) {
        throw new Error(`${advisoryApi} sent a malformed record for advisory ${id}`);
    }
    return record;
}

/**
 * What one complete advisory record says about a replaced version and a
 * candidate that replaces it, for the package named by `entry`.
 *
 * Only `affected` entries that name this package (NuGet ids compare without
 * regard to case) and the NuGet ecosystem count. Returns
 * - `{ kind: 'unproven' }` when the record cannot be settled: a matching entry
 *   has a SEMVER or ECOSYSTEM range this gate cannot evaluate (`last_affected`,
 *   `limit`, a version NuGet cannot parse, no `introduced` event, a malformed
 *   shape), a `versions` value NuGet cannot parse, no range of a supported type
 *   and no `versions` list (a GIT-only entry), a matching entry affects the
 *   candidate by range or `versions` list, or the replaced version is affected without a `fixed`
 *   event that closes its own interval and sits at or below the candidate;
 * - `{ kind: 'unrelated' }` when every matching entry evaluates and none
 *   contains the replaced version (and none affects the candidate);
 * - `{ kind: 'fixed', fixed }` otherwise, `fixed` being the greatest closing
 *   `fixed` version of the intervals that contain the replaced version.
 *
 * A fix closing a different interval proves a different transition and is not
 * credited. A `versions` list can show the replaced version affected but gives no
 * fix; a list that does not name the replaced version means a GIT-only entry
 * does not apply. A GIT range beside a SEMVER or ECOSYSTEM range in one entry
 * is skipped.
 */
function judgeAdvisory(record, entry, replacedText, candidateText) {
    const replaced = parseNuGetVersion(replacedText);
    const candidate = parseNuGetVersion(candidateText);
    let related = false;
    let closing = null;
    for (const affected of record.affected ?? []) {
        const pkg = affected.package;
        if (!isPlainObject(pkg) || typeof pkg.name !== 'string' || pkg.ecosystem !== OSV_ECOSYSTEM) continue;
        if (pkg.name.toLowerCase() !== entry.id.toLowerCase()) continue;
        if (affected.versions !== undefined && !Array.isArray(affected.versions)) return { kind: 'unproven' };
        if (affected.ranges !== undefined && !Array.isArray(affected.ranges)) return { kind: 'unproven' };
        // `versions` values compare by NuGet equality, the comparison range
        // ordering uses; a value NuGet cannot parse cannot be compared and
        // leaves the advisory unresolved.
        const listed = [];
        for (const text of affected.versions ?? []) {
            const version = parseNuGetVersion(text);
            if (version === null) return { kind: 'unproven' };
            listed.push(version);
        }
        const isListed = (version) => listed.some((item) => compareNuGetVersions(item, version) === 0);
        if (isListed(candidate)) return { kind: 'unproven' };
        let contains = isListed(replaced);
        let fixedFromRange = true;
        let intervals = false;
        let evaluated = false;
        for (const range of affected.ranges ?? []) {
            if (!isPlainObject(range)) return { kind: 'unproven' };
            if (range.type !== 'SEMVER' && range.type !== 'ECOSYSTEM') continue;
            evaluated = true;
            const events = parseRangeEvents(range.events);
            if (events === null) return { kind: 'unproven' };
            if (affectedByEvents(events, candidate)) return { kind: 'unproven' };
            if (!affectedByEvents(events, replaced)) continue;
            contains = true;
            intervals = true;
            const end = intervalEnd(events, replaced);
            if (end === null || end.kind !== 'fixed' || compareEvent(end.version, candidate) > 0) {
                fixedFromRange = false;
            } else if (closing === null || compareEvent(end.version, closing.version) > 0) {
                closing = end;
            }
        }
        // An entry for this package with no range this gate can evaluate (GIT
        // only) is settled by its `versions` list, or is unresolved without one.
        if (!evaluated && affected.versions === undefined) return { kind: 'unproven' };
        if (!contains) continue;
        related = true;
        // A version list alone, or an interval that is open or closes late, is no fix.
        if (!intervals || !fixedFromRange) return { kind: 'unproven' };
    }
    if (!related) return { kind: 'unrelated' };
    return { kind: 'fixed', fixed: closing.text };
}

/**
 * The event that closes the interval of `events` containing `version`: the
 * first event past it in OSV's order. Null when nothing follows.
 */
function intervalEnd(events, version) {
    return orderEvents(events).find((event) => compareEvent(event.version, version) > 0) ?? null;
}

function orderEvents(events) {
    return [...events].sort((a, b) => compareEvent(a.version, b.version) || (a.kind === 'fixed') - (b.kind === 'fixed'));
}

/**
 * Events of a SEMVER or ECOSYSTEM range as `{ kind, version, text }`, `version`
 * being the string "ZERO" for `introduced: "0"`, or null when the range gives no
 * usable evidence (a shape that is not a list of single-key `introduced` and
 * `fixed` events, `last_affected`, `limit`, a version NuGet cannot parse, or no
 * `introduced` event).
 */
function parseRangeEvents(events) {
    if (!Array.isArray(events)) return null;
    const parsed = [];
    for (const event of events) {
        if (!isPlainObject(event)) return null;
        const keys = Object.keys(event);
        if (keys.length !== 1 || (keys[0] !== 'introduced' && keys[0] !== 'fixed')) return null;
        const kind = keys[0];
        const text = event[kind];
        if (kind === 'introduced' && text === '0') {
            parsed.push({ kind, version: 'ZERO', text });
            continue;
        }
        const version = parseNuGetVersion(text);
        if (version === null) return null;
        parsed.push({ kind, version, text });
    }
    return parsed.some((event) => event.kind === 'introduced') ? parsed : null;
}

function compareEvent(a, b) {
    if (a === 'ZERO' || b === 'ZERO') return (a === 'ZERO' ? 0 : 1) - (b === 'ZERO' ? 0 : 1);
    return compareNuGetVersions(a, b);
}

/** OSV's range evaluation: affected from an `introduced`, clear from a `fixed`. */
function affectedByEvents(events, version) {
    let affected = false;
    for (const event of orderEvents(events)) {
        if (compareEvent(event.version, version) > 0) break;
        affected = event.kind === 'introduced';
    }
    return affected;
}

/** One git command in the directory of a file; throws when git fails. */
function git(directory, ...args) {
    return execFileSync('git', ['-C', directory, ...args], {
        encoding: 'utf8',
        timeout: REQUEST_TIMEOUT_MS,
        maxBuffer: 256 * 1024 * 1024,
        stdio: ['ignore', 'pipe', 'ignore'],
    });
}

/**
 * The exact commit the CI event names as the base, or null: `pull_request.base.sha`
 * for a pull request event, `before` for a push (all zeros for a new branch).
 * The commit is never a moving branch tip. The default shallow checkout may not
 * hold it, so it is fetched alone, at depth 1; a commit that still cannot be
 * read is no base.
 */
function discoverBaseCommit(directory) {
    try {
        const eventPath = process.env.GITHUB_EVENT_PATH;
        if (process.env.GITHUB_EVENT_NAME === 'workflow_dispatch') {
            return git(directory, 'rev-parse', '--verify', 'HEAD^').trim();
        }
        if (!eventPath) return null;
        const event = JSON.parse(readFileSync(eventPath, 'utf8'));
        const sha = isPlainObject(event?.pull_request) ? event.pull_request.base?.sha : event?.before;
        if (typeof sha !== 'string' || !/^[0-9a-f]{40,64}$/.test(sha)) return null;
        if (/^0+$/.test(sha)) return null;
        try {
            git(directory, 'cat-file', '-e', `${sha}^{commit}`);
        } catch {
            git(directory, 'fetch', '--no-tags', '--depth=1', 'origin', sha);
            git(directory, 'cat-file', '-e', `${sha}^{commit}`);
        }
        return sha;
    } catch {
        return null;
    }
}

/**
 * The commit whose files are the base: for a given ref, the merge base with
 * HEAD; with no ref, the event's exact commit from `discoverBaseCommit`,
 * compared as itself because a shallow clone cannot compute a merge base. Null
 * when there is none.
 */
function resolveBaseCommit(directory, baseRef) {
    try {
        if (!baseRef) return discoverBaseCommit(directory);
        return git(directory, 'merge-base', 'HEAD', baseRef).trim();
    } catch {
        return null;
    }
}

/**
 * Restore the base without running a build or sharing the candidate's package
 * directory. NuGet Audit is disabled only here because the base is expected to
 * contain the version under advisory.
 */
function restoreBase(commit, expiresAt) {
    const scratch = mkdtempSync(resolve(tmpdir(), 'ezclassify-nuget-base-'));
    try {
        const root = resolve(scratch, 'source');
        mkdirSync(root);
        const archive = resolve(scratch, 'base.tar');
        git(repositoryRoot, 'archive', '--format=tar', `--output=${archive}`, commit);
        execFileSync('tar', ['-xf', archive, '-C', root], { timeout: REQUEST_TIMEOUT_MS });
        execFileSync('dotnet', [
            'restore', SOLUTION, '--source', NUGET_ORG_FEED,
            '--packages', resolve(scratch, 'packages'), '--no-http-cache', '-p:NuGetAudit=false',
        ], {
            cwd: root,
            timeout: Math.max(1, Math.min(120_000, expiresAt - Date.now())),
            stdio: ['ignore', 'pipe', 'pipe'],
        });
        const base = collectRestoredPackages(solutionAssetsPaths(root), root);
        if (!base.publicFeedOnly || base.refused.length > 0) return null;
        return {
            directPins: base.directPins,
            targetsByProject: new Map(
                [...base.targetsByGraph.values()].filter(({ project }) => project).map(({ project, targets }) => [project, targets]),
            ),
        };
    } catch {
        return null;
    } finally {
        rmSync(scratch, { recursive: true, force: true });
    }
}

/** A committed file as it was at `commit`, or null. */
function readBaseFile(filePath, commit) {
    try {
        return git(dirname(filePath), 'show', `${commit}:./${basename(filePath)}`);
    } catch {
        return null;
    }
}

/**
 * What one tool manifest pins, as lowercase `id -> Set(lowercase version)`, or
 * null when the text is not readable.
 */
function parseToolPins(text) {
    const versions = new Map();
    try {
        for (const [id, tool] of Object.entries(JSON.parse(text).tools ?? {})) {
            if (typeof tool?.version !== 'string') continue;
            addVersion(versions, id, tool.version);
        }
    } catch {
        return null;
    }
    return versions;
}

/**
 * Decide whether a package inside the window is a security fix, judged inside
 * a project's restore graph or a tool manifest at the base and current commits.
 * Returns `{ unchanged: true }` when the base pins that same version,
 * `{ replaced, fixes }` (advisory id to the fixed version that closes the
 * replaced version's interval and covers the candidate) when it is a security
 * fix, `null` when it is neither, and `{ reason }` when the advisory source
 * could not say.
 *
 * It is a security fix when, with the replaced versions being the ones the base
 * pins for this package that this source no longer resolves: the candidate and
 * every replaced version parse as NuGet versions; OSV has at least one active
 * advisory that names this package and contains a replaced version; every such
 * advisory settles as fixed (see `judgeAdvisory`); and OSV has no active
 * advisory for the candidate.
 */
async function judgeYoungEntry(entry, view, advisoryApi, deadline) {
    const key = entry.id.toLowerCase();
    const candidate = entry.version.toLowerCase();
    const holds = (versions, version) => [...(versions ?? [])].some((held) => sameVersion(held, version));
    if (holds(view.base?.get(key), candidate)) {
        return !view.directPins || holds(view.directPins.get(key), candidate) ? { unchanged: true } : null;
    }
    const candidateVersion = parseNuGetVersion(entry.version);
    if (candidateVersion === null || !view.base) return null;
    const replaced = [...(view.base.get(key) ?? [])].filter(
        (version) => !sameVersion(version, candidate) && !holds(view.current.get(key), version),
    );
    if (replaced.length === 0 || replaced.some((version) => {
        const oldVersion = parseNuGetVersion(version);
        return oldVersion === null ||
            (view.directPins && compareNuGetVersions(oldVersion, candidateVersion) >= 0);
    })) return null;
    try {
        const fixes = new Map();
        for (const version of replaced) {
            for (const record of await fetchAdvisories(advisoryApi, entry, version, deadline, true)) {
                const verdict = judgeAdvisory(record, entry, version, entry.version);
                if (verdict.kind === 'unrelated') continue;
                if (verdict.kind === 'unproven') return null;
                fixes.set(record.id, verdict.fixed);
            }
        }
        if (fixes.size === 0) return null;
        if ((await fetchAdvisories(advisoryApi, entry, entry.version, deadline, false)).length > 0) return null;
        return { replaced, fixes };
    } catch (cause) {
        return {
            reason:
                'the advisory source could not confirm a security fix: ' +
                `${deadline.aborted ? 'the run passed its time bound' : cause instanceof Error ? cause.message : String(cause)}`,
        };
    }
}

/**
 * Find the exact minimum dependency versions required by an admitted package.
 * For a pin already on the base, follow only versions also resolved on the base.
 */
function requiredPackages(root, requirements, base) {
    const required = new Set();
    const visit = [root];
    for (const parent of visit) {
        for (const key of requirements.get(parent) ?? []) {
            if (key === root || required.has(key)) continue;
            if (base) {
                const [id, version] = key.split('@');
                if (![...(base.get(id) ?? [])].some((old) => sameVersion(old, version))) continue;
            }
            required.add(key);
            visit.push(key);
        }
    }
    return required;
}

/**
 * True when two pinned version strings name the same NuGet version (`1.0` and
 * `1.0.0.0` do). A string NuGet cannot parse only equals itself.
 */
function sameVersion(a, b) {
    const left = parseNuGetVersion(a);
    const right = parseNuGetVersion(b);
    if (left === null || right === null) return a === b;
    return compareNuGetVersions(left, right) === 0;
}

/**
 * Run `worker` over `items` with at most `limit` in flight. The worker must not
 * throw; it reports failure in its result.
 */
async function mapLimited(items, limit, worker) {
    const results = new Array(items.length);
    let next = 0;
    async function lane() {
        while (next < items.length) {
            const index = next++;
            results[index] = await worker(items[index]);
        }
    }
    await Promise.all(Array.from({ length: Math.min(limit, items.length) }, lane));
    return results;
}

function label(entry) {
    return entry.version ? `${entry.id}@${entry.version}` : entry.id;
}

function reportSecurityFix(entry, verdicts) {
    const fixes = new Map(verdicts.flatMap((verdict) => [...(verdict?.fixes ?? [])]));
    const replaced = [...new Set(verdicts.flatMap((verdict) => verdict?.replaced ?? []))];
    console.log(
        `Dependency quarantine security fix: ${label(entry)} replaces ${replaced.join(', ')}; ` +
            `${[...fixes].map(([id, fixed]) => `${id} fixed in ${fixed}`).join(', ')}.`,
    );
}

async function main() {
    const options = parseArguments(process.argv.slice(2));
    const quarantineDays = resolveQuarantineDays(options);
    const overallTimeoutMs = resolveOverallTimeout();
    const registration = resolveRegistration(options);
    const advisoryApi = resolveAdvisoryApi(options);
    const baseRef = resolveBaseRef(options);
    const toolManifests = resolveToolManifests(options);

    const restored = collectRestoredPackages(resolveAssetsPaths(options));
    const tools = collectTools(toolManifests, restored.packages);
    const packages = [...restored.packages.values()];

    const summary =
        `${packages.length} third-party NuGet package(s), ${tools} of them pinned tools; ` +
        `skipped ${restored.projectReferences} project reference(s) as first-party`;

    const unknown = [...restored.refused];
    const violations = [];
    const young = [];
    let securityFixes = 0;
    let alreadyPinned = 0;
    let requiredDependencies = 0;

    if (quarantineDays === 0) {
        console.log(`Dependency quarantine window is 0 days; nothing to check (${summary}).`);
    } else {
        const overall = new AbortController();
        const expiresAt = Date.now() + overallTimeoutMs;
        const timer = setTimeout(
            () => overall.abort(new Error('overall time limit reached')),
            overallTimeoutMs,
        );
        timer.unref();
        const results = await mapLimited(packages, CONCURRENCY, async (entry) => {
            try {
                if (overall.signal.aborted) throw overall.signal.reason;
                return { entry, published: await fetchPublishTime(registration, entry, overall.signal) };
            } catch (cause) {
                const reason = overall.signal.aborted
                    ? `the run passed its ${overallTimeoutMs} ms bound before it was checked`
                    : cause instanceof Error
                      ? cause.message
                      : String(cause);
                return { entry, reason };
            }
        });
        const cutoff = Date.now() - quarantineDays * MILLISECONDS_PER_DAY;
        for (const result of results) {
            if (result.reason !== undefined) {
                unknown.push(result);
                continue;
            }
            const publishedAt = Date.parse(result.published);
            if (Number.isNaN(publishedAt)) {
                unknown.push({
                    entry: result.entry,
                    reason: `the registry gave an unreadable publish time "${result.published}"`,
                });
                continue;
            }
            if (publishedAt > cutoff) {
                young.push({
                    ...result,
                    clears: new Date(publishedAt + quarantineDays * MILLISECONDS_PER_DAY).toISOString(),
                });
            }
        }

        if (young.length > 0) {
            const toolViews = new Map();
            let baseRestore;
            const viewsOf = (source, entry) => {
                const restoreGraph = restored.targetsByGraph.get(source);
                if (restoreGraph) {
                    if (baseRestore === undefined) {
                        const commit = resolveBaseCommit(repositoryRoot, baseRef);
                        baseRestore = commit && restoreBase(commit, expiresAt);
                        if (!baseRestore) {
                            console.error('Dependency quarantine: the base restore is unavailable; young restored packages keep the window.');
                        }
                    }
                    const baseTargets = baseRestore?.targetsByProject.get(restoreGraph.project);
                    const views = [];
                    for (const [name, target] of restoreGraph.targets) {
                        if (!target.requirements.has(packageKey(entry))) continue;
                        views.push({
                            target,
                            current: target.versions,
                            base: baseTargets?.get(name)?.versions,
                            directPins: baseRestore?.directPins ?? new Map(),
                        });
                    }
                    return views.length > 0 ? views : [{}];
                }

                if (!toolViews.has(source)) {
                    const current = new Map();
                    for (const { id, version, sources: held } of packages) {
                        if (held.has(source)) addVersion(current, id, version);
                    }
                    const commit = resolveBaseCommit(dirname(source), baseRef);
                    const text = commit === null ? null : readBaseFile(source, commit);
                    const base = text === null ? null : parseToolPins(text);
                    if (base === null) {
                        console.error(
                            'Dependency quarantine: the base could not be read, so no security fix or unchanged version is admitted.',
                        );
                    }
                    toolViews.set(source, { current, base });
                }
                return [toolViews.get(source)];
            };
            const requiredByTarget = new Map();
            const pending = [];
            for (const violation of young) {
                const { entry } = violation;
                if (!restored.publicFeedOnly) {
                    violations.push(violation);
                    continue;
                }
                const views = [...entry.sources].flatMap((source) => viewsOf(source, entry));
                const verdicts = new Map();
                const haveBase = views.every((view) => view.base);
                for (const view of views) {
                    verdicts.set(view, haveBase ? await judgeYoungEntry(entry, view, advisoryApi, overall.signal) : null);
                }
                const key = packageKey(entry);
                for (const [{ target, base }, verdict] of verdicts) {
                    if (!target || !verdict || verdict.reason !== undefined) continue;
                    if (!requiredByTarget.has(target)) requiredByTarget.set(target, new Map());
                    const required = requiredByTarget.get(target);
                    for (const dependency of requiredPackages(key, target.requirements, verdict.unchanged ? base : undefined)) {
                        required.set(dependency, label(entry));
                    }
                }
                const values = [...verdicts.values()];
                if (values.some((verdict) => verdict === null || verdict.reason !== undefined)) {
                    pending.push({ violation, verdicts });
                    continue;
                }
                if (values.every((verdict) => verdict.unchanged)) {
                    alreadyPinned += 1;
                } else {
                    securityFixes += 1;
                    reportSecurityFix(entry, values);
                }
            }
            for (const { violation, verdicts } of pending) {
                const { entry } = violation;
                const values = [...verdicts.values()];
                const parents = [...verdicts]
                    .filter(([, verdict]) => verdict === null || verdict.reason !== undefined)
                    .map(([{ target }]) => requiredByTarget.get(target)?.get(packageKey(entry)));
                if (parents.every(Boolean)) {
                    try {
                        const advisories = await fetchAdvisories(advisoryApi, entry, entry.version, overall.signal, false);
                        if (advisories.length === 0) {
                            if (values.some((verdict) => verdict?.fixes)) {
                                securityFixes += 1;
                                reportSecurityFix(entry, values);
                            } else {
                                requiredDependencies += 1;
                            }
                            console.log(`Dependency quarantine required dependency: ${label(entry)} for ${[...new Set(parents)].join(', ')}.`);
                            continue;
                        }
                    } catch (cause) {
                        unknown.push({ entry, reason: `could not confirm required dependency is clear: ${cause.message}` });
                        continue;
                    }
                }
                const unreadable = values.find((verdict) => verdict?.reason !== undefined);
                if (unreadable) unknown.push({ entry, reason: unreadable.reason });
                else violations.push(violation);
            }
        }
        clearTimeout(timer);
    }

    if (unknown.length > 0) {
        console.error(
            `Dependency quarantine: could not confirm the publish time of ${unknown.length} package(s), so the gate fails closed.`,
        );
        for (const { entry, reason } of unknown) {
            console.error(`  ${label(entry)}: ${reason}`);
        }
        process.exitCode = 1;
    }

    if (violations.length > 0) {
        console.error(
            `Dependency quarantine: ${violations.length} third-party package(s) were published less than ${quarantineDays} day(s) ago.`,
        );
        for (const violation of violations) {
            console.error(
                `  ${label(violation.entry)} (${violation.entry.where}) published ${violation.published}, clears ${violation.clears}`,
            );
        }
        console.error('Wait out the window, or pin an older version, before taking these in.');
        process.exitCode = 1;
    }

    if (process.exitCode) return;
    if (quarantineDays === 0) return;

    console.log(
        `Dependency quarantine passed: ${summary}. ` +
            (securityFixes > 0 || alreadyPinned > 0 || requiredDependencies > 0
                ? `Admitted ${securityFixes} security fix(es) and ${alreadyPinned} package(s) already pinned unchanged on the base${requiredDependencies ? `, plus ${requiredDependencies} required dependencies` : ''}; every other checked package is older than ${quarantineDays} day(s).`
                : `Every checked package is older than ${quarantineDays} day(s).`),
    );
}

main().catch((error) => {
    console.error(error instanceof Error ? error.message : String(error));
    process.exitCode = 1;
});
