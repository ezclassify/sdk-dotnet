/**
 * Contract tests for check-dependency-age.mjs, the third-party publish-time
 * quarantine over the NuGet restore graph and the pinned .NET tools.
 *
 * Hermetic: the gate is pointed at throwaway restore graphs and tool manifests
 * and at a local http server that stands in for nuget.org's registration hive
 * (gzip-encoded, as nuget.org serves it),
 * so no test reaches the network. Run with `node --test scripts/*.test.mjs`.
 */
import { execFile, execFileSync } from 'node:child_process';
import { copyFileSync, mkdirSync, mkdtempSync, realpathSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { tmpdir } from 'node:os';
import { delimiter, dirname, resolve } from 'node:path';
import { after, before, describe, it } from 'node:test';
import assert from 'node:assert/strict';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { gzipSync } from 'node:zlib';

const repositoryRoot = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const gate = resolve(repositoryRoot, 'scripts/check-dependency-age.mjs');

const DAY_MS = 86_400_000;
const NUGET_ORG = 'https://api.nuget.org/v3/index.json';

/** Registration stand-in: lowercase `id/version` to its leaf document. */
const leaves = {};
/**
 * OSV stand-in: `name@version` to the advisory records it answers with. A name
 * starting `Down.` answers 500; other prefixes answer a broken envelope.
 */
const advisories = {};
/** Every package and version the OSV stand-in was asked about. */
const queries = [];
/** OSV record endpoint stand-in: advisory id to its full record. */
const records = {};
/** Every path the stand-in was asked for, to prove what was not requested. */
const requests = [];

let server;
let registration;

function isoDaysAgo(days) {
    return new Date(Date.now() - days * DAY_MS).toISOString();
}

function publish(id, version, published, listed = true) {
    leaves[`${id.toLowerCase()}/${version.toLowerCase()}`] = { listed, published };
}

before(async () => {
    server = createServer((req, res) => {
        const path = req.url ?? '/';
        if (req.method === 'GET' && path.startsWith('/v1/vulns/')) {
            const record = records[decodeURIComponent(path.slice('/v1/vulns/'.length))];
            res.writeHead(record ? 200 : 404, { 'content-type': 'application/json' });
            res.end(JSON.stringify(record ?? {}));
            return;
        }
        if (req.method === 'POST' && path === '/v1/query') {
            let text = '';
            req.on('data', (chunk) => (text += chunk));
            req.on('end', () => {
                const { version, package: pkg } = JSON.parse(text);
                queries.push(`${pkg.name}@${version}`);
                const answer = (body) => {
                    res.writeHead(200, { 'content-type': 'application/json' });
                    res.end(JSON.stringify(body));
                };
                if (pkg.name.startsWith('Down.')) return void res.writeHead(500).end('{}');
                if (pkg.name.startsWith('Garbled.')) return answer({ vulns: 'none' });
                if (pkg.name.startsWith('ErrorEnvelope.')) return answer({ error: 'advisory lookup unavailable' });
                if (pkg.name.startsWith('Array.')) return answer([]);
                if (pkg.name.startsWith('Badvulns.')) return answer({ vulns: [1] });
                if (pkg.name.startsWith('Badtoken.')) return answer({ vulns: [], next_page_token: 5 });
                if (pkg.name.startsWith('Emptytoken.')) return answer({ vulns: [], next_page_token: '' });
                if (pkg.name.startsWith('Endless.')) return answer({ vulns: [], next_page_token: 'more' });
                const found = advisories[`${pkg.ecosystem}:${pkg.name}@${version}`] ?? [];
                // An id-only answer must be completed from the record endpoint.
                answer({ vulns: pkg.name.startsWith('Idonly.') ? found.map(({ id }) => ({ id })) : found });
            });
            return;
        }
        requests.push(path);
        const match = /^\/([^/]+)\/([^/]+)\.json$/.exec(path);
        const key = match ? `${decodeURIComponent(match[1])}/${decodeURIComponent(match[2])}` : '';
        if (key.startsWith('broken.package/')) {
            res.writeHead(500).end('{}');
            return;
        }
        // Accepts the connection and never answers, for the overall bound.
        if (key.startsWith('hanging.package/')) return;
        const leaf = leaves[key];
        if (!leaf) {
            res.writeHead(404).end('{}');
            return;
        }
        res.writeHead(200, { 'content-type': 'application/json', 'content-encoding': 'gzip' });
        res.end(gzipSync(JSON.stringify(leaf)));
    });
    await new Promise((done) => server.listen(0, '127.0.0.1', done));
    registration = `http://127.0.0.1:${server.address().port}`;
});

after(async () => {
    server.closeAllConnections();
    await new Promise((done, fail) => server.close((err) => (err ? fail(err) : done())));
});

function scratch(name, contents) {
    const dir = mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-'));
    const path = resolve(dir, name);
    writeFileSync(path, contents);
    return path;
}

/**
 * Write a project.assets.json in the shape restore writes. `libraries` maps
 * `Id/version` to `package` or `project`.
 */
function assetsWith(libraries = {}, sources = [NUGET_ORG]) {
    return scratch(
        'project.assets.json',
        JSON.stringify({
            version: 4,
            targets: {},
            libraries: Object.fromEntries(
                Object.entries(libraries).map(([key, type]) => [key, { type, path: key.toLowerCase() }]),
            ),
            project: {
                restore: { sources: Object.fromEntries(sources.map((source) => [source, {}])) },
            },
        }),
    );
}

function toolsWith(tools = {}) {
    return scratch(
        'dotnet-tools.json',
        JSON.stringify({
            version: 1,
            isRoot: true,
            tools: Object.fromEntries(
                Object.entries(tools).map(([id, version]) => [id, { version, commands: [id] }]),
            ),
        }),
    );
}

function toolsText(tools) {
    return JSON.stringify({
        version: 1,
        isRoot: true,
        tools: Object.fromEntries(Object.entries(tools).map(([id, version]) => [id, { version, commands: [id] }])),
    });
}

/**
 * A throwaway git repository whose first commit holds the base tool manifests
 * and whose second holds the head ones (`{ tools, other }`, each id to version;
 * `other` is a second manifest). Returns the environment that points the gate at
 * the manifests with `HEAD~1` as the base.
 */
function repositoryWith(base, head) {
    const dir = mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-git-'));
    const git = (...args) =>
        execFileSync('git', ['-c', 'user.name=t', '-c', 'user.email=t@example.test', '-C', dir, ...args], { stdio: 'ignore' });
    git('init', '-q');
    for (const pins of [base, head]) {
        writeFileSync(resolve(dir, 'dotnet-tools.json'), toolsText(pins.tools ?? {}));
        writeFileSync(resolve(dir, 'other-tools.json'), toolsText(pins.other ?? {}));
        git('add', '-A');
        git('commit', '-q', '--allow-empty', '-m', 'pins');
    }
    return {
        EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS: [resolve(dir, 'dotnet-tools.json'), resolve(dir, 'other-tools.json')].join(','),
        EZCLASSIFY_DEPENDENCY_AGE_BASE_REF: 'HEAD~1',
    };
}

/**
 * A committed base and a candidate with one restored target. The restore
 * stand-in can only read the fixture after the gate checks out the base.
 */
function repositoryWithRestore(base, candidate, {
    multiTarget = false,
    baseProject = 'Client',
    candidateProject = baseProject,
} = {}) {
    const dir = mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-restore-'));
    const script = resolve(dir, 'scripts/check-dependency-age.mjs');
    mkdirSync(dirname(script));
    copyFileSync(gate, script);
    copyFileSync(resolve(repositoryRoot, 'scripts/nuget-version.mjs'), resolve(dir, 'scripts/nuget-version.mjs'));
    mkdirSync(resolve(dir, 'Client'));
    for (const project of new Set([baseProject, candidateProject])) {
        writeFileSync(resolve(dir, `Client/${project}.csproj`), '<Project />');
    }

    function graph(entries, projectName, root) {
        const libraries = {};
        const frameworks = {};
        const targets = {};
        for (const [target, packages] of Object.entries(multiTarget ? entries : { 'net8.0': entries })) {
            const dependencies = {};
            const resolved = {};
            for (const [name, { version, direct, requires }] of Object.entries(packages)) {
                const key = `${name}/${version}`;
                libraries[key] = { type: 'package' };
                resolved[key] = { type: 'package', dependencies: requires };
                if (direct) dependencies[name] = { target: 'Package', version: `[${version}, )`, versionCentrallyManaged: true };
            }
            frameworks[target] = { dependencies };
            targets[target] = resolved;
        }
        return JSON.stringify({
            libraries,
            targets,
            project: {
                restore: { projectPath: `${root}/Client/${projectName}.csproj`, sources: { [NUGET_ORG]: {} } },
                frameworks,
            },
        });
    }

    const git = (...args) =>
        execFileSync('git', ['-c', 'user.name=t', '-c', 'user.email=t@example.test', '-C', dir, ...args], { stdio: 'ignore' });
    git('init', '-q');
    writeFileSync(resolve(dir, 'EzClassify.sln'), `Project("test") = "Client", "Client/${baseProject}.csproj"\n`);
    writeFileSync(resolve(dir, 'restore-fixture.json'), graph(base, baseProject, '/__RESTORE_ROOT__'));
    git('add', 'EzClassify.sln', 'restore-fixture.json', `Client/${baseProject}.csproj`);
    git('commit', '-qm', 'base');
    writeFileSync(resolve(dir, 'EzClassify.sln'), `Project("test") = "Client", "Client/${candidateProject}.csproj"\n`);
    writeFileSync(resolve(dir, 'restore-fixture.json'), graph(candidate, candidateProject, '/__RESTORE_ROOT__'));
    git('add', 'EzClassify.sln', 'restore-fixture.json', `Client/${candidateProject}.csproj`);
    git('commit', '-q', '--allow-empty', '-m', 'candidate');

    const assets = resolve(dir, 'Client/obj/project.assets.json');
    mkdirSync(dirname(assets), { recursive: true });
    writeFileSync(assets, graph(candidate, candidateProject, realpathSync(dir)));
    const bin = resolve(dir, 'bin');
    mkdirSync(bin);
    writeFileSync(resolve(bin, 'dotnet'), `#!/bin/sh
set -eu
test "$1" = restore
test "$2" = EzClassify.sln
test "$3" = --source
test "$4" = ${NUGET_ORG}
mkdir -p Client/obj
sed "s|/__RESTORE_ROOT__|$(pwd -P)|g" restore-fixture.json > Client/obj/project.assets.json
`, { mode: 0o755 });

    return {
        script,
        assets,
        env: { PATH: [bin, process.env.PATH].join(delimiter), EZCLASSIFY_DEPENDENCY_AGE_BASE_REF: 'HEAD^' },
    };
}

/**
 * Run the gate. Asynchronous on purpose: the stand-in registry is served from
 * this same process, so a synchronous spawn would block the event loop and the
 * gate's requests would never be answered.
 */
function run({ script = gate, assets = assetsWith(), tools = toolsWith(), env = {}, nodeArguments = [] } = {}) {
    return new Promise((settle) => {
        execFile(
            process.execPath,
            [...nodeArguments, script],
            {
                cwd: repositoryRoot,
                env: {
                    ...process.env,
                    EZCLASSIFY_DEPENDENCY_AGE_ASSETS: assets,
                    EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS: tools,
                    EZCLASSIFY_DEPENDENCY_AGE_NUGET_REGISTRATION: registration,
                    EZCLASSIFY_DEPENDENCY_AGE_ADVISORY_API: registration,
                    EZCLASSIFY_DEPENDENCY_AGE_BASE_REF: '',
                    BASE_SHA: '',
                    GITHUB_BASE_REF: '',
                    GITHUB_EVENT_NAME: '',
                    GITHUB_EVENT_PATH: '',
                    ...env,
                },
                encoding: 'utf8',
            },
            (error, stdout, stderr) => {
                settle({ status: error === null ? 0 : (error.code ?? 1), output: `${stdout}${stderr}` });
            },
        );
    });
}

describe('dependency quarantine, NuGet restore graph', () => {
    it('refuses a package published inside the window and says when it clears', async () => {
        const published = isoDaysAgo(2);
        publish('Fresh.Package', '1.4.0', published);
        const result = await run({ assets: assetsWith({ 'Fresh.Package/1.4.0': 'package' }) });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /1 third-party package\(s\) were published less than 7 day\(s\) ago/);
        const clears = new Date(Date.parse(published) + 7 * DAY_MS).toISOString();
        assert.ok(result.output.includes(`Fresh.Package@1.4.0 (`), result.output);
        assert.ok(result.output.includes(`published ${published}, clears ${clears}`), result.output);
    });

    it('passes a package published outside the window', async () => {
        publish('Settled.Package', '2.0.1', isoDaysAgo(40));
        const result = await run({ assets: assetsWith({ 'Settled.Package/2.0.1': 'package' }) });
        assert.equal(result.status, 0, result.output);
        assert.match(result.output, /Dependency quarantine passed: 1 third-party NuGet package\(s\)/);
    });

    it('asks the registration hive by lowercase id and version', async () => {
        publish('Mixed.Case', '3.0.0-Preview.1', isoDaysAgo(40));
        const before = requests.length;
        const result = await run({ assets: assetsWith({ 'Mixed.Case/3.0.0-Preview.1': 'package' }) });
        assert.equal(result.status, 0, result.output);
        assert.deepEqual(requests.slice(before), ['/mixed.case/3.0.0-preview.1.json']);
    });

    it('asks nuget.org\'s SemVer 2.0.0 registration hive by default', async () => {
        // The SemVer 1.0.0 hive answers 404 for a version like this one. A
        // preloaded fetch sends the default hive to the stand-in and refuses
        // any other URL, so a pass proves which hive the gate asked.
        publish('Dotted.Prerelease', '2.0.0-beta.1', isoDaysAgo(40));
        const preload = scratch(
            'route-nuget-org.mjs',
            `const hive = 'https://api.nuget.org/v3/registration5-gz-semver2/';
const original = globalThis.fetch;
globalThis.fetch = (url, init) => {
    const target = String(url);
    if (!target.startsWith(hive)) throw new Error('unexpected registry URL ' + target);
    return original(${JSON.stringify(`${registration}/`)} + target.slice(hive.length), init);
};
`,
        );
        const result = await run({
            assets: assetsWith({ 'Dotted.Prerelease/2.0.0-beta.1': 'package' }),
            nodeArguments: ['--import', pathToFileURL(preload).href],
            // An undefined value drops the variable, so the gate uses its default.
            env: { EZCLASSIFY_DEPENDENCY_AGE_NUGET_REGISTRATION: undefined },
        });
        assert.equal(result.status, 0, result.output);
        assert.match(result.output, /Dependency quarantine passed: 1 third-party NuGet package\(s\)/);
    });

    it('skips a project reference as first-party, asking no registry', async () => {
        // The stand-in does not know the project and would answer 404, which
        // fails closed, so a pass proves it was not looked up.
        const before = requests.length;
        const result = await run({ assets: assetsWith({ 'EzClassify.Rest.Client/1.0.0-dev.1': 'project' }) });
        assert.equal(result.status, 0, result.output);
        assert.match(result.output, /skipped 1 project reference\(s\) as first-party/);
        assert.equal(requests.length, before);
    });

    it('holds an EzClassify-named package to the window like any other', async () => {
        publish('EzClassify.Lookalike', '1.0.0', new Date().toISOString());
        const result = await run({ assets: assetsWith({ 'EzClassify.Lookalike/1.0.0': 'package' }) });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /EzClassify\.Lookalike@1\.0\.0 \(.*\) published/);
    });

    it('checks a package shared by two projects once and one resolved at two versions at both', async () => {
        publish('Twice.Package', '1.0.0', isoDaysAgo(90));
        publish('Twice.Package', '1.1.0', isoDaysAgo(1));
        const before = requests.length;
        const result = await run({
            assets: [
                assetsWith({ 'Twice.Package/1.0.0': 'package' }),
                assetsWith({ 'Twice.Package/1.0.0': 'package', 'Twice.Package/1.1.0': 'package' }),
            ].join(','),
        });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /Twice\.Package@1\.1\.0 \(.*\) published/);
        assert.doesNotMatch(result.output, /Twice\.Package@1\.0\.0 \(.*\) published/);
        assert.equal(requests.length - before, 2);
    });

    it('checks the pinned tools too', async () => {
        publish('fresh-tool', '6.3.1', isoDaysAgo(3));
        const result = await run({ tools: toolsWith({ 'fresh-tool': '6.3.1' }) });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /fresh-tool@6\.3\.1 \(.*dotnet-tools\.json\) published/);
    });

    it('fails closed when the registry cannot be reached', async () => {
        publish('Settled.Package', '2.0.1', isoDaysAgo(40));
        const result = await run({
            assets: assetsWith({ 'Settled.Package/2.0.1': 'package' }),
            env: { EZCLASSIFY_DEPENDENCY_AGE_NUGET_REGISTRATION: 'http://127.0.0.1:1' },
        });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /fails closed/);
        assert.match(result.output, /Settled\.Package@2\.0\.1: could not reach http:\/\/127\.0\.0\.1:1/);
    });

    it('fails closed on a registry error and on a version the registry does not know', async () => {
        const result = await run({
            assets: assetsWith({ 'Broken.Package/1.0.0': 'package', 'Phantom.Package/9.9.9': 'package' }),
        });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /Broken\.Package@1\.0\.0: http:\/\/127\.0\.0\.1:\d+ answered 500/);
        assert.match(result.output, /Phantom\.Package@9\.9\.9: http:\/\/127\.0\.0\.1:\d+ answered 404/);
    });

    it('fails closed on a version with no publish time', async () => {
        publish('Unlisted.Package', '1.0.0', '1900-01-01T00:00:00+00:00', false);
        leaves['dateless.package/1.0.0'] = { listed: true };
        const result = await run({
            assets: assetsWith({ 'Unlisted.Package/1.0.0': 'package', 'Dateless.Package/1.0.0': 'package' }),
        });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /Unlisted\.Package@1\.0\.0: .* is unlisted, so the registry gives it no publish time/);
        assert.match(result.output, /Dateless\.Package@1\.0\.0: the registry reports no publish time/);
    });

    it('still reports a real violation found alongside an unreadable package', async () => {
        publish('Fresh.Package', '1.4.0', isoDaysAgo(2));
        const result = await run({
            assets: assetsWith({ 'Broken.Package/1.0.0': 'package', 'Fresh.Package/1.4.0': 'package' }),
        });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /Broken\.Package@1\.0\.0: .*answered 500/);
        assert.match(result.output, /Fresh\.Package@1\.4\.0 \(.*\) published/);
    });

    it('fails closed on a restore that used a feed it cannot date', async () => {
        publish('Settled.Package', '2.0.1', isoDaysAgo(40));
        const result = await run({
            assets: assetsWith({ 'Settled.Package/2.0.1': 'package' }, [NUGET_ORG, 'https://feed.example.invalid/v3/index.json']),
        });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /restored with https:\/\/feed\.example\.invalid\/v3\/index\.json, a feed this gate cannot date/);
    });

    it('fails closed within its overall bound when the registry never answers', async () => {
        const started = Date.now();
        const result = await run({
            assets: assetsWith({ 'Hanging.Package/1.0.0': 'package' }),
            env: { EZCLASSIFY_DEPENDENCY_AGE_OVERALL_TIMEOUT_MS: '500' },
        });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /Hanging\.Package@1\.0\.0: the run passed its 500 ms bound before it was checked/);
        assert.ok(Date.now() - started < 10_000, `took ${Date.now() - started} ms`);
    });

    it('takes a shorter window from the environment', async () => {
        publish('Fresh.Package', '1.4.0', isoDaysAgo(2));
        const result = await run({
            assets: assetsWith({ 'Fresh.Package/1.4.0': 'package' }),
            env: { EZCLASSIFY_DEPENDENCY_AGE_DAYS: '1' },
        });
        assert.equal(result.status, 0, result.output);
        assert.match(result.output, /older than 1 day\(s\)/);
    });

    it('refuses a missing restore graph instead of passing', async () => {
        const result = await run({ assets: resolve(tmpdir(), 'no-such-dir', 'project.assets.json') });
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /project\.assets\.json does not exist\. Run `dotnet restore EzClassify\.sln` first\./);
    });
});

describe('dependency quarantine, security fixes and unchanged pins inside the window', () => {
    const CLEAN = [];
    /** An OSV record: `package` is affected over the range `events`. */
    const osv = (id, name, events, { ecosystem = 'NuGet', type = 'ECOSYSTEM', affected = {}, extra = {} } = {}) => ({
        id,
        affected: [{ package: { name, ecosystem }, ranges: [{ type, events }], ...affected }],
        ...extra,
    });
    const upTo = (fixed) => [{ introduced: '0' }, { fixed }];

    /** One young tool `id` pinned at `baseVersion` on the base manifest and at `headVersion` on the current one. */
    const runPins = (id, baseVersion, headVersion) => {
        publish(id, headVersion, isoDaysAgo(1));
        const pins = (version) => (version === undefined ? {} : { tools: { [id]: version } });
        const env = repositoryWith(pins(baseVersion), pins(headVersion));
        return run({ assets: assetsWith(), tools: env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS, env });
    };
    /** `id` pinned at 1.0.0 on the base and 1.0.1 on the head, with `found` advisories on 1.0.0. */
    const fixScenario = (id, found, candidateAdvisories = CLEAN) => {
        advisories[`NuGet:${id}@1.0.0`] = found;
        advisories[`NuGet:${id}@1.0.1`] = candidateAdvisories;
        for (const record of found) records[record.id] = record;
        return runPins(id, '1.0.0', '1.0.1');
    };
    /** The advisory is served id-only and its detailed record is `detail`. */
    const detailScenario = (id, advisoryId, detail) => {
        records[advisoryId] = detail;
        advisories[`NuGet:${id}@1.0.0`] = [{ id: advisoryId }];
        advisories[`NuGet:${id}@1.0.1`] = CLEAN;
        return runPins(id, '1.0.0', '1.0.1');
    };
    const refusedWithoutFix = (result) => {
        assert.equal(result.status, 1, result.output);
        assert.doesNotMatch(result.output, /security fix:/);
        assert.match(result.output, /published/);
    };

    it('admits a young version that advisory fix metadata puts outside the affected range, naming each fix', async () => {
        const result = await fixScenario('Fix.Package', [
            osv('GHSA-aaaa-bbbb-cccc', 'Fix.Package', [{ introduced: '1.0.0' }, { fixed: '1.0.1' }]),
            osv('CVE-2026-0001', 'Fix.Package', upTo('1.0.0-rc.1').concat([{ introduced: '1.0.0-rc.2' }, { fixed: '1.0.1' }])),
        ]);
        assert.equal(result.status, 0, result.output);
        assert.match(
            result.output,
            /security fix: Fix\.Package@1\.0\.1 replaces 1\.0\.0; GHSA-aaaa-bbbb-cccc fixed in 1\.0\.1, CVE-2026-0001 fixed in 1\.0\.1\./,
        );
        assert.match(result.output, /Admitted 1 security fix\(es\) and 0 package\(s\) already pinned/);
    });

    it('matches the package id without regard to case and orders versions as NuGet does', async () => {
        const result = await fixScenario('Cased.Package', [
            osv('GHSA-case-case-case', 'CASED.package', [{ introduced: '1.0' }, { fixed: '1.0.0.1' }]),
        ]);
        // 1.0.0.1 is above 1.0.0 and at or below the candidate 1.0.1.
        assert.equal(result.status, 0, result.output);
    });

    it('completes an id-only advisory answer from the record endpoint', async () => {
        const result = await fixScenario('Idonly.Package', [osv('GHSA-idon-idon-idon', 'Idonly.Package', upTo('1.0.1'))]);
        assert.equal(result.status, 0, result.output);
    });

    it('refuses a young version when the version it replaces has no advisory', async () => {
        refusedWithoutFix(await fixScenario('Clean.Package', CLEAN));
    });

    it('refuses when the advisory has no fixed event', async () => {
        refusedWithoutFix(await fixScenario('Nofix.Package', [osv('GHSA-nofx-nofx-nofx', 'Nofix.Package', [{ introduced: '0' }])]));
    });

    it('refuses when the fixed version is above the candidate', async () => {
        refusedWithoutFix(await fixScenario('Late.Package', [osv('GHSA-late-late-late', 'Late.Package', upTo('1.0.2'))]));
    });

    it('refuses when the candidate falls in a later affected interval', async () => {
        const events = [{ introduced: '0' }, { fixed: '1.0.0-rc.9' }, { introduced: '1.0.1' }, { fixed: '1.0.5' }];
        refusedWithoutFix(await fixScenario('Again.Package', [osv('GHSA-agan-agan-agan', 'Again.Package', events)]));
    });

    it('refuses when the advisory names another package or ecosystem', async () => {
        refusedWithoutFix(await fixScenario('Other.Package', [osv('GHSA-othr-othr-othr', 'Someone.Else', upTo('1.0.1'))]));
        refusedWithoutFix(await fixScenario('Eco.Package', [osv('GHSA-ecos-ecos-ecos', 'Eco.Package', upTo('1.0.1'), { ecosystem: 'npm' })]));
    });

    it('refuses when the replaced version is not in the affected range', async () => {
        refusedWithoutFix(await fixScenario('Outside.Package', [
            osv('GHSA-outs-outs-outs', 'Outside.Package', [{ introduced: '1.0.5' }, { fixed: '1.0.9' }]),
        ]));
    });

    it('refuses a last_affected, limit, GIT or versions-only entry as fix evidence', async () => {
        refusedWithoutFix(await fixScenario('Last.Package', [osv('GHSA-last-last-last', 'Last.Package', [{ introduced: '0' }, { last_affected: '1.0.0' }])]));
        refusedWithoutFix(await fixScenario('Limit.Package', [osv('GHSA-limt-limt-limt', 'Limit.Package', [{ introduced: '0' }, { fixed: '1.0.1' }, { limit: '1.0.9' }])]));
        refusedWithoutFix(await fixScenario('Git.Package', [osv('GHSA-gitt-gitt-gitt', 'Git.Package', upTo('abcdef'), { type: 'GIT', affected: { versions: ['1.0.0'] } })]));
        refusedWithoutFix(await fixScenario('List.Package', [{
            id: 'GHSA-list-list-list',
            affected: [{ package: { name: 'List.Package', ecosystem: 'NuGet' }, versions: ['1.0.0'] }],
        }]));
    });

    it('skips a GIT range and judges the ECOSYSTEM range beside it', async () => {
        const record = osv('GHSA-gits-gits-gits', 'Gitside.Package', upTo('1.0.1'));
        record.affected[0].ranges.push({ type: 'GIT', repo: 'https://example.test/r', events: [{ introduced: '0' }, { fixed: 'abcdef' }] });
        const result = await fixScenario('Gitside.Package', [record]);
        assert.equal(result.status, 0, result.output);
        assert.match(result.output, /GHSA-gits-gits-gits fixed in 1\.0\.1/);
    });

    it('refuses when one of two advisories lacks fix evidence', async () => {
        refusedWithoutFix(await fixScenario('Half.Package', [
            osv('GHSA-half-half-hal1', 'Half.Package', upTo('1.0.1')),
            osv('GHSA-half-half-hal2', 'Half.Package', [{ introduced: '0' }]),
        ]));
    });

    it('refuses when the candidate still has an advisory of its own', async () => {
        refusedWithoutFix(await fixScenario(
            'Still.Package',
            [osv('GHSA-stil-stil-stl1', 'Still.Package', upTo('1.0.1'))],
            [osv('GHSA-stil-stil-stl2', 'Still.Package', [{ introduced: '1.0.1' }])],
        ));
    });

    it('ignores a withdrawn advisory, alone or beside a real one', async () => {
        const withdrawn = { withdrawn: '2026-11-01T00:00:00Z' };
        refusedWithoutFix(await fixScenario('Withdrawn.Package', [osv('GHSA-wthd-wthd-wth1', 'Withdrawn.Package', upTo('1.0.1'), { extra: withdrawn })]));
        const result = await fixScenario('Mixed.Package', [
            osv('GHSA-mixd-mixd-mxd1', 'Mixed.Package', [{ introduced: '0' }], { extra: withdrawn }),
            osv('GHSA-mixd-mixd-mxd2', 'Mixed.Package', upTo('1.0.1')),
        ]);
        assert.equal(result.status, 0, result.output);
        assert.doesNotMatch(result.output, /GHSA-mixd-mixd-mxd1/);
    });

    it('fails and names the package on a malformed, partial or unreachable answer', async () => {
        for (const id of ['Down.Package', 'Garbled.Package', 'Array.Package', 'Badvulns.Package', 'Badtoken.Package', 'Emptytoken.Package', 'Endless.Package']) {
            const result = await fixScenario(id, [osv('GHSA-brkn-brkn-brkn', id, upTo('1.0.1'))]);
            assert.equal(result.status, 1, `${id}: ${result.output}`);
            assert.match(result.output, new RegExp(`${id}@1\\.0\\.1: the advisory source could not confirm a security fix`));
        }
    });

    it('credits only the fix that closes the interval containing the replaced version', async () => {
        const twoIntervals = (last) => [{ introduced: '0' }, { fixed: '0.5.0' }, { introduced: '0.9.0' }, ...last];
        const admitted = await fixScenario('Twice.Package', [osv('GHSA-twic-twic-twc1', 'Twice.Package', twoIntervals([{ fixed: '1.0.1' }]))]);
        assert.equal(admitted.status, 0, admitted.output);
        assert.match(admitted.output, /GHSA-twic-twic-twc1 fixed in 1\.0\.1/);
        // The earlier interval's fix is at or below the candidate but closes another transition.
        refusedWithoutFix(await fixScenario('Open.Package', [osv('GHSA-open-open-opn1', 'Open.Package', twoIntervals([]))]));
        refusedWithoutFix(await fixScenario('Lateint.Package', [osv('GHSA-ltin-ltin-ltn1', 'Lateint.Package', twoIntervals([{ fixed: '1.5.0' }]))]));
    });

    it('refuses when the candidate sits in another entry of the advisory for this package', async () => {
        const record = osv('GHSA-entr-entr-entr', 'Entry.Package', upTo('1.0.1'));
        record.affected.push({
            package: { name: 'Entry.Package', ecosystem: 'NuGet' },
            ranges: [{ type: 'ECOSYSTEM', events: [{ introduced: '1.0.1' }, { fixed: '1.0.9' }] }],
        });
        refusedWithoutFix(await fixScenario('Entry.Package', [record]));
    });

    it('refuses an entry for this package that cannot be evaluated', async () => {
        refusedWithoutFix(await fixScenario('Badver.Package', [osv('GHSA-badv-badv-badv', 'Badver.Package', [{ introduced: '0' }, { fixed: 'not-a-version' }])]));
        const record = osv('GHSA-uneval-uneval-1', 'Unevaluable.Package', upTo('1.0.1'));
        record.affected.push({
            package: { name: 'Unevaluable.Package', ecosystem: 'NuGet' },
            ranges: [{ type: 'ECOSYSTEM', events: [{ introduced: '2.0.0' }, { last_affected: '2.1.0' }] }],
        });
        refusedWithoutFix(await fixScenario('Unevaluable.Package', [record]));
    });

    it('validates a detailed advisory record as strictly as a query record', async () => {
        const good = (id, advisoryId) => osv(advisoryId, id, upTo('1.0.1'));
        const admitted = await detailScenario('Idonly.Ok.Package', 'GHSA-dtl1-dtl1-dtl1', good('Idonly.Ok.Package', 'GHSA-dtl1-dtl1-dtl1'));
        assert.equal(admitted.status, 0, admitted.output);
        // Withdrawn in the detail: not credited, and with nothing else there is no fix.
        refusedWithoutFix(await detailScenario('Idonly.Gone.Package', 'GHSA-dtl2-dtl2-dtl2', {
            ...good('Idonly.Gone.Package', 'GHSA-dtl2-dtl2-dtl2'), withdrawn: '2026-11-01T00:00:00Z',
        }));
        for (const [id, advisoryId, detail] of [
            ['Idonly.Id.Package', 'GHSA-dtl3-dtl3-dtl3', good('Idonly.Id.Package', 'GHSA-other-other-oth')],
            ['Idonly.Bare.Package', 'GHSA-dtl4-dtl4-dtl4', { id: 'GHSA-dtl4-dtl4-dtl4' }],
            ['Idonly.Shape.Package', 'GHSA-dtl5-dtl5-dtl5', { id: 'GHSA-dtl5-dtl5-dtl5', affected: 'all' }],
        ]) {
            const result = await detailScenario(id, advisoryId, detail);
            assert.equal(result.status, 1, `${id}: ${result.output}`);
            assert.match(result.output, new RegExp(`${id}@1\\.0\\.1: the advisory source could not confirm a security fix`));
        }
    });

    it('refuses a young tool that is new on the current manifest', async () => {
        advisories['NuGet:New.Package@1.0.0'] = [osv('GHSA-newp-newp-newp', 'New.Package', upTo('1.0.1'))];
        refusedWithoutFix(await runPins('New.Package', undefined, '1.0.1'));
    });

    it('refuses without a readable base', async () => {
        advisories['NuGet:Unbased.Package@1.0.0'] = [osv('GHSA-unbs-unbs-unbs', 'Unbased.Package', upTo('1.0.1'))];
        publish('Unbased.Package', '1.0.1', isoDaysAgo(1));
        const env = repositoryWith({ tools: { 'Unbased.Package': '1.0.0' } }, { tools: { 'Unbased.Package': '1.0.1' } });
        for (const baseRef of ['', 'no-such-ref']) {
            const result = await run({
                assets: assetsWith(),
                tools: env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS,
                env: { ...env, EZCLASSIFY_DEPENDENCY_AGE_BASE_REF: baseRef },
            });
            refusedWithoutFix(result);
            assert.match(result.output, /the base could not be read/);
        }
    });

    it('takes the replaced version only from the same manifest file', async () => {
        advisories['NuGet:Split.Tool@1.0.0'] = [osv('GHSA-splt-splt-splt', 'Split.Tool', upTo('1.0.1'))];
        advisories['NuGet:Split.Tool@1.0.1'] = CLEAN;
        records['GHSA-splt-splt-splt'] = advisories['NuGet:Split.Tool@1.0.0'][0];
        publish('Split.Tool', '1.0.1', isoDaysAgo(1));
        // The base pinned the old version in one manifest; the current pin is in another.
        const env = repositoryWith({ tools: { 'Split.Tool': '1.0.0' } }, { other: { 'Split.Tool': '1.0.1' } });
        const result = await run({ assets: assetsWith(), tools: env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS, env });
        refusedWithoutFix(result);
    });

    describe('security fixes resolved by NuGet', () => {
        it('refuses a restored package without restore evidence even when a tool with the same name has a fix', async () => {
            advisories['NuGet:Restored.Package@1.0.0'] = [osv('GHSA-rest-rest-rest', 'Restored.Package', upTo('1.0.1'))];
            advisories['NuGet:Restored.Package@1.0.1'] = CLEAN;
            publish('Restored.Package', '1.0.1', isoDaysAgo(1));
            publish('Pinned.Package', '1.0.1', isoDaysAgo(1));
            const env = repositoryWith(
                { tools: { 'Restored.Package': '1.0.0', 'Pinned.Package': '1.0.1' } },
                { tools: { 'Restored.Package': '1.0.1', 'Pinned.Package': '1.0.1' } },
            );
            const asked = queries.length;
            const result = await run({
                assets: assetsWith({ 'Restored.Package/1.0.1': 'package', 'Pinned.Package/1.0.1': 'package' }),
                tools: env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS,
                env,
            });
            assert.equal(result.status, 1, result.output);
            assert.match(result.output, /Restored\.Package@1\.0\.1 \(.*\) published/);
            assert.match(result.output, /Pinned\.Package@1\.0\.1 \(.*\) published/);
            assert.doesNotMatch(result.output, /security fix:|already pinned/);
            assert.equal(queries.length, asked);
        });

        const manifest = (version, requires, direct = false) => ({ version, direct, requires });
        function publishFix(id) {
            publish(id, '1.0.1', isoDaysAgo(1));
            advisories[`NuGet:${id}@1.0.0`] = [osv('GHSA-test-test-test', id, upTo('1.0.1'))];
        }

        it('admits a proven fix and its required minimum dependencies from the base restore', async () => {
            publishFix('Fix.Restored');
            publish('Fix.Required', '1.0.1', isoDaysAgo(1));
            publish('Fix.Nested', '1.0.1', isoDaysAgo(1));
            const result = await run(repositoryWithRestore(
                { 'Fix.Restored': manifest('1.0.0', {}, true) },
                {
                    'Fix.Restored': manifest('1.0.1', { 'Fix.Required': '1.0.1' }, true),
                    'Fix.Required': manifest('1.0.1', { 'Fix.Nested': '[1.0.1, 2.0.0)' }),
                    'Fix.Nested': manifest('1.0.1'),
                },
            ));
            assert.equal(result.status, 0, result.output);
            assert.match(result.output, /security fix: Fix\.Restored@1\.0\.1 replaces 1\.0\.0/);
            assert.match(result.output, /required dependency: Fix\.Required@1\.0\.1/);
            assert.match(result.output, /required dependency: Fix\.Nested@1\.0\.1/);
        });

        it('blocks unrelated, above-minimum, and advisory-affected dependencies beside a proven fix', async () => {
            publishFix('Fix.Mixed');
            for (const id of ['Fresh.Unrelated', 'Fresh.AboveMinimum', 'Fresh.Affected']) publish(id, '1.0.2', isoDaysAgo(1));
            advisories['NuGet:Fresh.Affected@1.0.2'] = [osv('GHSA-test-test-bad1', 'Fresh.Affected', upTo('1.0.3'))];
            const result = await run(repositoryWithRestore(
                { 'Fix.Mixed': manifest('1.0.0', {}, true) },
                {
                    'Fix.Mixed': manifest('1.0.1', { 'Fresh.AboveMinimum': '1.0.1', 'Fresh.Affected': '1.0.2' }, true),
                    'Fresh.Unrelated': manifest('1.0.2'),
                    'Fresh.AboveMinimum': manifest('1.0.2'),
                    'Fresh.Affected': manifest('1.0.2'),
                },
            ));
            assert.equal(result.status, 1, result.output);
            assert.match(result.output, /security fix: Fix\.Mixed@1\.0\.1/);
            assert.match(result.output, /3 third-party package\(s\) were published less than 7 day/);
            assert.doesNotMatch(result.output, /required dependency:/);
        });

        it('fails closed when the advisory service cannot verify a required dependency', async () => {
            publishFix('Fix.UnavailableCompanion');
            publish('ErrorEnvelope.Companion', '1.0.1', isoDaysAgo(1));
            const result = await run(repositoryWithRestore(
                { 'Fix.UnavailableCompanion': manifest('1.0.0', {}, true) },
                {
                    'Fix.UnavailableCompanion': manifest('1.0.1', { 'ErrorEnvelope.Companion': '1.0.1' }, true),
                    'ErrorEnvelope.Companion': manifest('1.0.1'),
                },
            ));
            assert.equal(result.status, 1, result.output);
            assert.match(result.output, /ErrorEnvelope\.Companion@1\.0\.1: could not confirm required dependency/);
        });

        it('does not borrow base evidence from another project in the same directory', async () => {
            publishFix('Fix.OtherProject');
            const result = await run(repositoryWithRestore(
                { 'Fix.OtherProject': manifest('1.0.0', {}, true) },
                { 'Fix.OtherProject': manifest('1.0.1', {}, true) },
                { candidateProject: 'NewClient' },
            ));
            assert.equal(result.status, 1, result.output);
            assert.match(result.output, /Fix\.OtherProject@1\.0\.1 .* published/);
            assert.doesNotMatch(result.output, /security fix:/);
        });

        it('does not borrow a dependency edge from another target of the same project', async () => {
            publishFix('Fix.OneTarget');
            publish('Companion.Shared', '1.0.1', isoDaysAgo(10));
            publish('Fresh.OtherTarget', '1.0.1', isoDaysAgo(1));
            const base = {
                'net8.0': { 'Fix.OneTarget': manifest('1.0.0', {}, true) },
                'netstandard2.0': { 'Companion.Shared': manifest('1.0.1') },
            };
            const candidate = {
                'net8.0': {
                    'Fix.OneTarget': manifest('1.0.1', { 'Companion.Shared': '1.0.1' }, true),
                    'Companion.Shared': manifest('1.0.1'),
                },
                'netstandard2.0': {
                    'Companion.Shared': manifest('1.0.1', { 'Fresh.OtherTarget': '1.0.1' }),
                    'Fresh.OtherTarget': manifest('1.0.1'),
                },
            };
            const result = await run(repositoryWithRestore(base, candidate, { multiTarget: true }));
            assert.equal(result.status, 1, result.output);
            assert.match(result.output, /security fix: Fix\.OneTarget@1\.0\.1/);
            assert.match(result.output, /Fresh\.OtherTarget@1\.0\.1 .* published/);
            assert.doesNotMatch(result.output, /required dependency:/);
        });

        it('combines a fix in one target with minimum dependency evidence in another', async () => {
            publishFix('Fix.MixedEvidence');
            publishFix('Fix.SecondTarget');
            const base = {
                'net8.0': { 'Fix.MixedEvidence': manifest('1.0.0', {}, true) },
                'netstandard2.0': { 'Fix.SecondTarget': manifest('1.0.0', {}, true) },
            };
            const candidate = {
                'net8.0': { 'Fix.MixedEvidence': manifest('1.0.1', {}, true) },
                'netstandard2.0': {
                    'Fix.SecondTarget': manifest('1.0.1', { 'Fix.MixedEvidence': '1.0.1' }, true),
                    'Fix.MixedEvidence': manifest('1.0.1'),
                },
            };
            const result = await run(repositoryWithRestore(base, candidate, { multiTarget: true }));
            assert.equal(result.status, 0, result.output);
            assert.match(result.output, /security fix: Fix\.MixedEvidence@1\.0\.1/);
            assert.match(result.output, /required dependency: Fix\.MixedEvidence@1\.0\.1 for Fix\.SecondTarget@1\.0\.1/);
        });

        it('admits an unchanged direct pin and its retained dependency, but refuses a new transitive resolution', async () => {
            for (const id of ['Keep.Direct', 'Keep.Required', 'Keep.Unpinned']) publish(id, '1.0.1', isoDaysAgo(1));
            const base = {
                'Keep.Direct': manifest('1.0.1', { 'Keep.Required': '1.0.1' }, true),
                'Keep.Required': manifest('1.0.1'),
            };
            const fixture = repositoryWithRestore(base, base);
            const unchanged = await run(fixture);
            assert.equal(unchanged.status, 0, unchanged.output);
            assert.match(unchanged.output, /1 package\(s\) already pinned unchanged/);
            assert.match(unchanged.output, /required dependency: Keep\.Required@1\.0\.1/);

            const newResolution = { ...base, 'Keep.Unpinned': manifest('1.0.1') };
            const refused = await run(repositoryWithRestore(newResolution, newResolution));
            assert.equal(refused.status, 1, refused.output);
            assert.match(refused.output, /Keep\.Unpinned@1\.0\.1 .* published/);
        });

        it('keeps the ordinary window for a tool when a restore used a local folder feed', async () => {
            advisories['NuGet:Folder.Tool@1.0.0'] = [osv('GHSA-fold-fold-fold', 'Folder.Tool', upTo('1.0.1'))];
            advisories['NuGet:Folder.Tool@1.0.1'] = CLEAN;
            publish('Folder.Tool', '1.0.1', isoDaysAgo(1));
            const env = repositoryWith({ tools: { 'Folder.Tool': '1.0.0' } }, { tools: { 'Folder.Tool': '1.0.1' } });
            const asked = queries.length;
            const result = await run({
                assets: assetsWith({}, [NUGET_ORG, '/var/local-feed']),
                tools: env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS,
                env,
            });
            refusedWithoutFix(result);
            assert.equal(queries.length, asked);
        });
    });

    describe('advisory entries of other kinds', () => {
        const git = (range, extra = {}) => ({ package: { name: 'Gitonly.Package', ecosystem: 'NuGet' }, ranges: [{ type: 'GIT', repo: 'https://example.test/r', events: range }], ...extra });
        const fixAdvisory = (id) => osv(id, 'Gitonly.Package', upTo('1.0.1'));
        const withEntries = (id, ...entries) => ({ id, affected: entries });

        it('keeps the window for a queried package with GIT-only evidence, even beside an advisory that proves a fix', async () => {
            const result = await fixScenario('Gitonly.Package', [
                fixAdvisory('GHSA-gofx-gofx-gof1'),
                withEntries('GHSA-gogt-gogt-gog2', git(upTo('abc123'))),
            ]);
            refusedWithoutFix(result);
        });

        it('lets a package-less or other-package supplemental entry sit beside explicit fix evidence', async () => {
            const record = fixAdvisory('GHSA-supp-supp-sup1');
            record.affected.push(
                { ranges: [{ type: 'GIT', events: upTo('abc123') }] },
                { package: { name: 'Someone.Else', ecosystem: 'NuGet' }, ranges: [{ type: 'GIT', events: upTo('abc123') }] },
                git(upTo('abc123'), { versions: ['0.9.0'] }),
            );
            // The matching package's own GIT range beside its ECOSYSTEM range is skipped as well.
            record.affected[0].ranges.push({ type: 'GIT', events: upTo('abc123') });
            const result = await fixScenario('Gitonly.Package', [record]);
            assert.equal(result.status, 0, result.output);
            assert.match(result.output, /GHSA-supp-supp-sup1 fixed in 1\.0\.1/);
        });

        it('settles a GIT-only entry by its versions list: unlisted does not apply, listed gives no fix', async () => {
            const admitted = await fixScenario('Gitonly.Package', [
                fixAdvisory('GHSA-gnot-gnot-gnt1'),
                withEntries('GHSA-gnot-gnot-gnt2', git(upTo('abc123'), { versions: ['0.5.0'] })),
            ]);
            assert.equal(admitted.status, 0, admitted.output);
            refusedWithoutFix(await fixScenario('Gitonly.Package', [
                fixAdvisory('GHSA-glst-glst-gls1'),
                withEntries('GHSA-glst-glst-gls2', git(upTo('abc123'), { versions: ['1.0.0'] })),
            ]));
        });

        it('compares versions lists by NuGet equality and refuses a value it cannot parse', async () => {
            // 1.0.1.0 and 1.0.1+build are the candidate 1.0.1 by NuGet equality.
            for (const [id, listed] of [['Equal.Zero', '1.0.1.0'], ['Equal.Build', '1.0.1+build.5']]) {
                const record = osv(`GHSA-${id}`, id, upTo('1.0.1'), { affected: { versions: [listed] } });
                refusedWithoutFix(await fixScenario(id, [record]));
            }
            const record = osv('GHSA-bad-list', 'Badlist.Package', upTo('1.0.1'), { affected: { versions: ['one point oh'] } });
            refusedWithoutFix(await fixScenario('Badlist.Package', [record]));
        });
    });

    it('admits a young version the base already pins unchanged, asking no advisory source', async () => {
        const result = await runPins('Down.Held.Package', '1.0.1', '1.0.1');
        assert.equal(result.status, 0, result.output);
        assert.match(result.output, /0 security fix\(es\) and 1 package\(s\) already pinned unchanged on the base/);
        assert.doesNotMatch(result.output, /security fix:/);
        assert.equal(queries.filter((query) => query.startsWith('Down.Held')).length, 0);
    });

    it('treats a base pin and a restored version that NuGet reads as equal as unchanged', async () => {
        const result = await runPins('Short.Held.Package', '1.0', '1.0.0');
        assert.equal(result.status, 0, result.output);
        assert.match(result.output, /0 security fix\(es\) and 1 package\(s\) already pinned unchanged on the base/);
    });

    it('refuses a young version the base pins at a different version without an advisory to clear', async () => {
        refusedWithoutFix(await runPins('Bumped.Package', '1.0.0', '1.0.2'));
    });

    describe('base discovery from the CI event', () => {
        const git = (dir, ...args) =>
            execFileSync('git', ['-c', 'user.name=t', '-c', 'user.email=t@example.test', '-C', dir, ...args], {
                encoding: 'utf8',
                stdio: ['ignore', 'pipe', 'ignore'],
            }).trim();

        /**
         * A shallow clone, as actions/checkout leaves one, whose origin has
         * since gained a base commit (`main`) the clone does not hold. The
         * clone's own head commit pins `headVersion`. Returns the gate's
         * environment for the clone, the origin and the base commit's sha.
         */
        function shallowClone(id, baseVersion, headVersion) {
            const origin = mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-origin-'));
            git(origin, 'init', '-q', '-b', 'main');
            git(origin, 'commit', '-q', '--allow-empty', '-m', 'initial');
            const clone = mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-clone-'));
            execFileSync('git', ['clone', '-q', '--depth=1', `file://${origin}`, clone]);
            writeFileSync(resolve(origin, 'dotnet-tools.json'), toolsText({ [id]: baseVersion }));
            git(origin, 'add', '-A');
            git(origin, 'commit', '-q', '-m', 'base');
            writeFileSync(resolve(clone, 'dotnet-tools.json'), toolsText({ [id]: headVersion }));
            git(clone, 'add', '-A');
            git(clone, 'commit', '-q', '-m', 'head');
            return {
                origin,
                env: {
                    EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS: resolve(clone, 'dotnet-tools.json'),
                },
                baseSha: git(origin, 'rev-parse', 'HEAD'),
            };
        }

        const eventFile = (event) => {
            const file = resolve(mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-event-')), 'event.json');
            writeFileSync(file, JSON.stringify(event));
            return file;
        };

        function fixture(id) {
            publish(id, '1.0.1', isoDaysAgo(1));
            advisories[`NuGet:${id}@1.0.0`] = [osv('GHSA-ci00-ci00-ci00', id, upTo('1.0.1'))];
            return shallowClone(id, '1.0.0', '1.0.1');
        }

        const runIn = (id, { env }, extra) =>
            run({ assets: assetsWith(), tools: env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS, env: { ...env, ...extra } });

        it('fetches the exact commit a pull request event names as its base', async () => {
            const fixed = fixture('Pr.Package');
            const result = await runIn('Pr.Package', fixed, {
                GITHUB_EVENT_PATH: eventFile({ pull_request: { base: { sha: fixed.baseSha } } }),
            });
            assert.equal(result.status, 0, result.output);
            assert.match(result.output, /security fix: Pr\.Package@1\.0\.1/);
        });

        it('fetches the commit the push event file names as before', async () => {
            const fixed = fixture('Push.Package');
            const result = await runIn('Push.Package', fixed, { GITHUB_EVENT_PATH: eventFile({ before: fixed.baseSha }) });
            assert.equal(result.status, 0, result.output);
            assert.match(result.output, /security fix: Push\.Package@1\.0\.1/);
        });

        it('compares the event commit even after the base branch has advanced', async () => {
            const fixed = fixture('Moved.Package');
            // The branch moves on: its tip now pins the candidate, so judging the tip would read "unchanged".
            writeFileSync(resolve(fixed.origin, 'dotnet-tools.json'), toolsText({ 'Moved.Package': '1.0.1' }));
            git(fixed.origin, 'add', '-A');
            git(fixed.origin, 'commit', '-q', '-m', 'advance');
            const result = await runIn('Moved.Package', fixed, {
                GITHUB_BASE_REF: 'main',
                GITHUB_EVENT_PATH: eventFile({ pull_request: { base: { sha: fixed.baseSha } } }),
            });
            assert.equal(result.status, 0, result.output);
            assert.match(result.output, /security fix: Moved\.Package@1\.0\.1 replaces 1\.0\.0/);
        });

        it('ignores an all-zero or malformed before and says the base could not be read', async () => {
            for (const [id, before] of [['Zero.Package', '0'.repeat(40)], ['Junk.Package', 'not-a-sha']]) {
                const result = await runIn(id, fixture(id), { GITHUB_EVENT_PATH: eventFile({ before }) });
                refusedWithoutFix(result);
                assert.match(result.output, /the base could not be read/);
            }
        });

        it('refuses when the event commit cannot be fetched', async () => {
            const result = await runIn('Nofetch.Package', fixture('Nofetch.Package'), {
                GITHUB_EVENT_PATH: eventFile({ before: 'a'.repeat(40) }),
            });
            refusedWithoutFix(result);
            assert.match(result.output, /the base could not be read/);
        });

        it('admits nothing when a given base ref has no merge base with HEAD', async () => {
            const fixed = fixture('Nomerge.Package');
            const clone = dirname(fixed.env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS);
            git(clone, 'fetch', '-q', '--no-tags', '--depth=1', 'origin', fixed.baseSha);
            git(clone, 'branch', 'unrelated-base', fixed.baseSha);
            const result = await runIn('Nomerge.Package', fixed, { EZCLASSIFY_DEPENDENCY_AGE_BASE_REF: 'unrelated-base' });
            refusedWithoutFix(result);
            assert.match(result.output, /the base could not be read/);
        });

        it('does not use GITHUB_BASE_REF alone as a base', async () => {
            const result = await runIn('Branch.Package', fixture('Branch.Package'), { GITHUB_BASE_REF: 'main' });
            refusedWithoutFix(result);
            assert.match(result.output, /the base could not be read/);
        });
    });
});
