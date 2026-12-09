/**
 * NuGet version parsing and precedence, as far as the dependency age gate needs
 * them: decide whether one published version sorts at or past another, the way
 * NuGet itself orders them. A version has one to four numeric parts (a missing
 * part is zero, so `1.0` equals `1.0.0.0`), an optional prerelease label and
 * optional build metadata, which is accepted and ignored. Prerelease labels are
 * dot-separated and compared case-insensitively: numeric labels numerically and
 * below alphanumeric ones, a shorter label list below a longer one it prefixes.
 *
 * @module
 */

const LABELS = '[0-9A-Za-z-]+(?:\\.[0-9A-Za-z-]+)*';
const NUGET_VERSION = new RegExp(
    `^(\\d+)(?:\\.(\\d+))?(?:\\.(\\d+))?(?:\\.(\\d+))?(?:-(${LABELS}))?(?:\\+${LABELS})?$`,
);

/** A parsed version, or null when `text` is not a valid NuGet version. */
export function parseNuGetVersion(text) {
    if (typeof text !== 'string') return null;
    const match = NUGET_VERSION.exec(text);
    if (match === null) return null;
    return {
        core: [1, 2, 3, 4].map((index) => BigInt(match[index] ?? '0')),
        prerelease: match[5] === undefined ? null : match[5].toLowerCase().split('.'),
    };
}

const sign = (difference) => (difference < 0 ? -1 : difference > 0 ? 1 : 0);

/** Negative, zero or positive as `a` sorts before, with or after `b`. */
export function compareNuGetVersions(a, b) {
    for (let index = 0; index < 4; index += 1) {
        const order = sign(a.core[index] - b.core[index]);
        if (order !== 0) return order;
    }
    if (a.prerelease === null || b.prerelease === null) {
        return (a.prerelease === null ? 1 : 0) - (b.prerelease === null ? 1 : 0);
    }
    const shared = Math.min(a.prerelease.length, b.prerelease.length);
    for (let index = 0; index < shared; index += 1) {
        const left = a.prerelease[index];
        const right = b.prerelease[index];
        const leftNumeric = /^\d+$/.test(left);
        const rightNumeric = /^\d+$/.test(right);
        if (leftNumeric && rightNumeric) {
            const order = sign(BigInt(left) - BigInt(right));
            if (order !== 0) return order;
        } else if (leftNumeric !== rightNumeric) {
            return leftNumeric ? -1 : 1;
        } else if (left !== right) {
            return left < right ? -1 : 1;
        }
    }
    return sign(a.prerelease.length - b.prerelease.length);
}
