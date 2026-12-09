/**
 * Contract tests for nuget-version.mjs: the precedence rules of NuGet versions
 * that the dependency age gate relies on to decide a version is past a fix.
 * Run with `node --test scripts/*.test.mjs`.
 */
import { describe, it } from 'node:test';
import assert from 'node:assert/strict';
import { compareNuGetVersions, parseNuGetVersion } from './nuget-version.mjs';

const order = (a, b) => compareNuGetVersions(parseNuGetVersion(a), parseNuGetVersion(b));

describe('NuGet version parsing', () => {
    it('accepts valid versions and rejects the rest', () => {
        for (const valid of ['1', '1.0', '1.0.0', '1.2.3.4', '01.0.0', '1.0.0-beta.1', '1.0.0-RC1', '1.0.0+build.5', '1.0.0-x-y.z+m']) {
            assert.notEqual(parseNuGetVersion(valid), null, valid);
        }
        for (const invalid of ['', 'v1.0.0', '1.0.0.0.0', '1.0.0-', '1.0.0+', ' 1.0.0', '1.0.0 ', '1.0.x', '1..0', '-1.0.0', '1.', '.1', '1.0.0-beta..1', '1.0.0-beta.', '1.0.0-beta_1', '1.0.0+build+x', '[1.0,2.0)', '1.0.0-bèta']) {
            assert.equal(parseNuGetVersion(invalid), null, invalid);
        }
        assert.equal(parseNuGetVersion(undefined), null);
    });
});

describe('NuGet version precedence', () => {
    it('orders the numeric parts numerically and pads missing parts with zero', () => {
        assert.equal(order('1.0.9', '1.0.10'), -1);
        assert.equal(order('1.10', '1.9.9'), 1);
        assert.equal(order('1.0', '1.0.0.0'), 0);
        assert.equal(order('1.0.0.1', '1.0.0'), 1);
    });

    it('ranks a prerelease below its release and ignores build metadata', () => {
        assert.equal(order('1.0.0-rc.1', '1.0.0'), -1);
        assert.equal(order('1.0.0+a', '1.0.0+b'), 0);
        assert.equal(order('1.0.0-rc.1+a', '1.0.0-rc.1'), 0);
    });

    it('applies the fourth part and padding to prereleases too', () => {
        assert.equal(order('1.0-beta', '1.0.0.0-beta'), 0);
        assert.equal(order('1.0.0.1-alpha', '1.0.0'), 1);
        assert.equal(order('1.0.0.1-alpha', '1.0.0.1'), -1);
        assert.equal(order('01.02.003', '1.2.3'), 0);
    });

    it('orders numeric labels by value and as a prefix of a longer label list', () => {
        assert.equal(order('1.0.0-beta.2', '1.0.0-beta.02'), 0);
        assert.equal(order('1.0.0-beta', '1.0.0-beta.0'), -1);
        assert.equal(order('1.0.0-1', '1.0.0-a'), -1);
        assert.equal(order('1.0.0-Alpha.1', '1.0.0-alpha.2'), -1);
        assert.equal(order('1.0.0-a-b', '1.0.0-a'), 1);
    });

    it('orders prerelease labels with numeric below alphanumeric, ignoring case', () => {
        const chain = ['1.0.0-alpha', '1.0.0-alpha.1', '1.0.0-alpha.beta', '1.0.0-beta', '1.0.0-beta.2', '1.0.0-beta.11', '1.0.0-rc.1', '1.0.0'];
        for (let index = 1; index < chain.length; index += 1) {
            assert.equal(order(chain[index - 1], chain[index]), -1, `${chain[index - 1]} < ${chain[index]}`);
            assert.equal(order(chain[index], chain[index - 1]), 1);
        }
        assert.equal(order('1.0.0-BETA', '1.0.0-beta'), 0);
    });
});
