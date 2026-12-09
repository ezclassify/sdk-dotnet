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
import { mkdtempSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { tmpdir } from 'node:os';
import { dirname, resolve } from 'node:path';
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
 * starting `Down.` answers 500; one starting `Garbled.` answers a wrong shape.
 */
const advisories = {};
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
        if (req.method === 'POST' && path === '/v1/query') {
            let text = '';
            req.on('data', (chunk) => (text += chunk));
            req.on('end', () => {
                const { version, package: pkg } = JSON.parse(text);
                if (pkg.name.startsWith('Down.')) {
                    res.writeHead(500).end('{}');
                    return;
                }
                res.writeHead(200, { 'content-type': 'application/json' });
                if (pkg.name.startsWith('Garbled.')) {
                    res.end('{"vulns":"none"}');
                    return;
                }
                res.end(JSON.stringify({ vulns: advisories[`${pkg.ecosystem}:${pkg.name}@${version}`] ?? [] }));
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

function propsText(versions) {
    return `<Project><ItemGroup>${Object.entries(versions)
        .map(([id, version]) => `<PackageVersion Include="${id}" Version="${version}" />`)
        .join('')}</ItemGroup></Project>`;
}

function toolsText(tools) {
    return JSON.stringify({
        version: 1,
        isRoot: true,
        tools: Object.fromEntries(Object.entries(tools).map(([id, version]) => [id, { version, commands: [id] }])),
    });
}

/**
 * A throwaway git repository whose first commit holds the base pins and whose
 * second holds the head pins (`{ props, tools }`, each id to version). Returns
 * the environment that points the gate at its files with `HEAD~1` as the base.
 */
function repositoryWith(base, head) {
    const dir = mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-git-'));
    const git = (...args) =>
        execFileSync('git', ['-c', 'user.name=t', '-c', 'user.email=t@example.test', '-C', dir, ...args], { stdio: 'ignore' });
    git('init', '-q');
    for (const pins of [base, head]) {
        writeFileSync(resolve(dir, 'Directory.Packages.props'), propsText(pins.props ?? {}));
        writeFileSync(resolve(dir, 'dotnet-tools.json'), toolsText(pins.tools ?? {}));
        git('add', '-A');
        git('commit', '-q', '--allow-empty', '-m', 'pins');
    }
    return {
        EZCLASSIFY_DEPENDENCY_AGE_CENTRAL_PACKAGES: resolve(dir, 'Directory.Packages.props'),
        EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS: resolve(dir, 'dotnet-tools.json'),
        EZCLASSIFY_DEPENDENCY_AGE_BASE_REF: 'HEAD~1',
    };
}

/**
 * Run the gate. Asynchronous on purpose: the stand-in registry is served from
 * this same process, so a synchronous spawn would block the event loop and the
 * gate's requests would never be answered.
 */
function run({ assets = assetsWith(), tools = toolsWith(), env = {}, nodeArguments = [] } = {}) {
    return new Promise((settle) => {
        execFile(
            process.execPath,
            [...nodeArguments, gate],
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
    const advisory = (id, extra = {}) => ({ id, ...extra });

    /** Run the gate over one young package whose base pins `baseVersion` and whose head restores `headVersion`. */
    const runFix = (id, baseVersion, headVersion, { tool = false } = {}) => {
        publish(id, headVersion, isoDaysAgo(1));
        const pins = (version) => (version === undefined ? {} : tool ? { tools: { [id]: version } } : { props: { [id]: version } });
        const env = repositoryWith(pins(baseVersion), pins(headVersion));
        return run({
            assets: tool ? assetsWith() : assetsWith({ [`${id}/${headVersion}`]: 'package' }),
            tools: tool ? env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS : toolsWith(),
            env,
        });
    };

    it('admits a young version that clears an advisory on the version it replaces', async () => {
        advisories['NuGet:Fix.Package@1.0.0'] = [advisory('GHSA-aaaa-bbbb-cccc'), advisory('CVE-2026-0001')];
        const result = await runFix('Fix.Package', '1.0.0', '1.0.1');
        assert.equal(result.status, 0, result.output);
        assert.match(
            result.output,
            /security fix: Fix\.Package@1\.0\.1 replaces 1\.0\.0 and clears CVE-2026-0001, GHSA-aaaa-bbbb-cccc\./,
        );
        assert.match(result.output, /Admitted 1 security fix\(es\) and 0 package\(s\) already pinned/);
    });

    it('admits a young pinned tool that clears an advisory on the version it replaces', async () => {
        advisories['NuGet:fix-tool@1.0.0'] = [advisory('GHSA-dddd-eeee-ffff')];
        const result = await runFix('fix-tool', '1.0.0', '1.0.1', { tool: true });
        assert.equal(result.status, 0, result.output);
        assert.match(result.output, /security fix: fix-tool@1\.0\.1 replaces 1\.0\.0 and clears GHSA-dddd-eeee-ffff\./);
    });

    it('refuses a young version when the version it replaces has no advisory', async () => {
        const result = await runFix('Clean.Package', '1.0.0', '1.0.1');
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /Clean\.Package@1\.0\.1 \(.*\) published/);
    });

    it('refuses a young version that still has an advisory of its own', async () => {
        advisories['NuGet:Still.Package@1.0.0'] = [advisory('GHSA-1111-2222-3333')];
        advisories['NuGet:Still.Package@1.0.1'] = [advisory('GHSA-1111-2222-3333')];
        const result = await runFix('Still.Package', '1.0.0', '1.0.1');
        assert.equal(result.status, 1, result.output);
        assert.doesNotMatch(result.output, /security fix:/);
    });

    it('refuses a young package that is new on the head', async () => {
        advisories['NuGet:New.Package@1.0.0'] = [advisory('GHSA-4444-5555-6666')];
        const result = await runFix('New.Package', undefined, '1.0.1');
        assert.equal(result.status, 1, result.output);
        assert.doesNotMatch(result.output, /security fix:/);
    });

    it('refuses without a readable base', async () => {
        advisories['NuGet:Unbased.Package@1.0.0'] = [advisory('GHSA-7777-8888-9999')];
        publish('Unbased.Package', '1.0.1', isoDaysAgo(1));
        const env = repositoryWith({ props: { 'Unbased.Package': '1.0.0' } }, { props: { 'Unbased.Package': '1.0.1' } });
        for (const baseRef of ['', 'no-such-ref']) {
            const result = await run({
                assets: assetsWith({ 'Unbased.Package/1.0.1': 'package' }),
                tools: env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS,
                env: { ...env, EZCLASSIFY_DEPENDENCY_AGE_BASE_REF: baseRef },
            });
            assert.equal(result.status, 1, result.output);
            assert.match(result.output, /Unbased\.Package@1\.0\.1 \(.*\) published/);
            assert.doesNotMatch(result.output, /security fix:/);
        }
    });

    it('ignores a withdrawn advisory on the version it replaces', async () => {
        advisories['NuGet:Withdrawn.Package@1.0.0'] = [advisory('GHSA-0000-0000-0000', { withdrawn: '2026-11-01T00:00:00Z' })];
        const result = await runFix('Withdrawn.Package', '1.0.0', '1.0.1');
        assert.equal(result.status, 1, result.output);
        assert.doesNotMatch(result.output, /security fix:/);
    });

    it('fails and names the package when the advisory source is down or malformed', async () => {
        for (const id of ['Down.Package', 'Garbled.Package']) {
            const result = await runFix(id, '1.0.0', '1.0.1');
            assert.equal(result.status, 1, result.output);
            assert.match(result.output, new RegExp(`${id}@1\\.0\\.1: the advisory source could not confirm a security fix`));
        }
    });

    it('admits a young version the base already pins unchanged, asking no advisory source', async () => {
        const result = await runFix('Down.Held.Package', '1.0.1', '1.0.1');
        assert.equal(result.status, 0, result.output);
        assert.match(result.output, /0 security fix\(es\) and 1 package\(s\) already pinned unchanged on the base/);
        assert.doesNotMatch(result.output, /security fix:/);
    });

    it('refuses a young version the base pins at a different version without an advisory to clear', async () => {
        // Same id, a newer version than the base pinned: not "unchanged".
        const result = await runFix('Bumped.Package', '1.0.0', '1.0.2');
        assert.equal(result.status, 1, result.output);
        assert.match(result.output, /Bumped\.Package@1\.0\.2 \(.*\) published/);
    });

    describe('base discovery from the CI environment', () => {
        const git = (dir, ...args) =>
            execFileSync('git', ['-c', 'user.name=t', '-c', 'user.email=t@example.test', '-C', dir, ...args], {
                encoding: 'utf8',
                stdio: ['ignore', 'pipe', 'ignore'],
            }).trim();

        /**
         * A shallow clone, as actions/checkout leaves one, whose origin has
         * since gained a base commit (`main`) the clone does not hold. The
         * clone's own head commit pins `head`. Returns the clone's environment
         * for the gate and the base commit's sha.
         */
        function shallowClone(id, baseVersion, headVersion) {
            const origin = mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-origin-'));
            git(origin, 'init', '-q', '-b', 'main');
            git(origin, 'commit', '-q', '--allow-empty', '-m', 'initial');
            const clone = mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-clone-'));
            execFileSync('git', ['clone', '-q', '--depth=1', `file://${origin}`, clone]);
            writeFileSync(resolve(origin, 'Directory.Packages.props'), propsText({ [id]: baseVersion }));
            writeFileSync(resolve(origin, 'dotnet-tools.json'), toolsText({}));
            git(origin, 'add', '-A');
            git(origin, 'commit', '-q', '-m', 'base');
            writeFileSync(resolve(clone, 'Directory.Packages.props'), propsText({ [id]: headVersion }));
            writeFileSync(resolve(clone, 'dotnet-tools.json'), toolsText({}));
            git(clone, 'add', '-A');
            git(clone, 'commit', '-q', '-m', 'head');
            return {
                env: {
                    EZCLASSIFY_DEPENDENCY_AGE_CENTRAL_PACKAGES: resolve(clone, 'Directory.Packages.props'),
                    EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS: resolve(clone, 'dotnet-tools.json'),
                },
                baseSha: git(origin, 'rev-parse', 'HEAD'),
            };
        }

        const eventFile = (before) => {
            const file = resolve(mkdtempSync(resolve(tmpdir(), 'ezclassify-dependency-age-event-')), 'event.json');
            writeFileSync(file, JSON.stringify({ before }));
            return file;
        };

        function fixture(id) {
            publish(id, '1.0.1', isoDaysAgo(1));
            advisories[`NuGet:${id}@1.0.0`] = [{ id: 'GHSA-ci00-ci00-ci00' }];
            return shallowClone(id, '1.0.0', '1.0.1');
        }

        const runIn = (id, { env }, extra) =>
            run({ assets: assetsWith({ [`${id}/1.0.1`]: 'package' }), tools: env.EZCLASSIFY_DEPENDENCY_AGE_TOOL_MANIFESTS, env: { ...env, ...extra } });

        it('fetches the pull request target branch named by GITHUB_BASE_REF', async () => {
            const result = await runIn('Pr.Package', fixture('Pr.Package'), { GITHUB_BASE_REF: 'main' });
            assert.equal(result.status, 0, result.output);
            assert.match(result.output, /security fix: Pr\.Package@1\.0\.1/);
        });

        it('fetches the commit the push event file names as before', async () => {
            const fixed = fixture('Push.Package');
            const result = await runIn('Push.Package', fixed, { GITHUB_EVENT_PATH: eventFile(fixed.baseSha) });
            assert.equal(result.status, 0, result.output);
            assert.match(result.output, /security fix: Push\.Package@1\.0\.1/);
        });

        it('ignores an all-zero before and says the base could not be read', async () => {
            const result = await runIn('Zero.Package', fixture('Zero.Package'), {
                GITHUB_EVENT_PATH: eventFile('0'.repeat(40)),
            });
            assert.equal(result.status, 1, result.output);
            assert.match(result.output, /Zero\.Package@1\.0\.1/);
            assert.match(result.output, /the base could not be read/);
        });

        it('refuses when the base cannot be fetched', async () => {
            const result = await runIn('Nofetch.Package', fixture('Nofetch.Package'), { GITHUB_BASE_REF: 'no-such-branch' });
            assert.equal(result.status, 1, result.output);
            assert.match(result.output, /Nofetch\.Package@1\.0\.1/);
            assert.match(result.output, /the base could not be read/);
            assert.doesNotMatch(result.output, /security fix:/);
        });
    });
});
