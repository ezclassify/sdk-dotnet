#!/usr/bin/env node
/**
 * Generates C# records, extensible tokens and response readers from the
 * canonical OpenAPI components in the vendored contract.
 *
 * Usage:
 *   node scripts/gen.mjs <schemas-dir> <openapi-file> <output-file> [--check]
 *
 * Build-time only, no runtime dependencies added to the integration.
 */

import fs from 'fs';
import path from 'path';
import { createHash } from 'crypto';
import { fileURLToPath } from 'url';

const [schemasDir, openapiFile, outputFile, mode] = process.argv.slice(2);

if (!schemasDir || !openapiFile || !outputFile || (mode && mode !== '--check')) {
  console.error('Usage: node scripts/gen.mjs <schemas-dir> <openapi-file> <output-file> [--check]');
  process.exit(1);
}

if (!fs.existsSync(openapiFile)) {
  throw new Error(`OpenAPI contract not found: ${openapiFile}`);
}

const openapiText = fs.readFileSync(openapiFile, 'utf8');
const OPENAPI_COMPONENTS = [
  'ArtifactReference', 'ContextResolution', 'DocumentResponseProjection',
  'DocumentAuditReport',
  'ContextDocumentAuditResult',
  'ContextSchemeProcessResult', 'ContextGuideEvaluationResult',
  'ContextAccessDecisionResult', 'AccessRequirementsDescription',
];
for (const component of OPENAPI_COMPONENTS) {
  if (!new RegExp(`^    ${component}:`, 'm').test(openapiText)) {
    throw new Error(`Canonical OpenAPI component is missing: ${component}`);
  }
}

/** Convert camelCase or kebab-case to PascalCase. */
function toPascalCase(name) {
  return name
    .split(/[-_]/)
    .map(s => s.charAt(0).toUpperCase() + s.slice(1))
    .join('');
}

// Inline objects that the contract embeds at one location still need names
// when a caller constructs one in C# or stores it separately.
const inlineModels = {
  'ConceptView.textInput': 'ConceptTextInput',
  'ErrorDetail.resource': 'ErrorResource',
  'GuideStructuralView.categories': 'GuideViewCategory',
  'SchemeStructuralView.categories': 'SchemeViewCategory',
  'SchemeSummary.roleFormats': 'SchemeRoleFormats',
  'ContextSchemeAggregateRequest.document': 'AggregateDocument',
};
const inlineTokens = {
  'AccessRuleResult.outcome': 'AccessRuleOutcome',
  'ConditionResult.outcome': 'ConditionOutcome',
  'ConceptSuggestion.source': 'SuggestionSource',
};

function namedTypes(schemas) {
  const records = new Map();
  const tokens = new Map();
  const bases = new Map();
  for (const [name, schema] of Object.entries(schemas)) {
    if (name.endsWith('Request')) continue; // the public operation methods take these members
    if (schema.properties || schema.discriminator) records.set(name, schema);
    if (schema.discriminator) {
      for (const item of schema.oneOf) bases.set(refName(item.$ref), name);
    }
    if (name !== 'RenderPreservation' && (schema.enum || schema.anyOf?.every((item) => item.const))) {
      tokens.set(name, schema);
    }
  }
  for (const [key, name] of Object.entries(inlineModels)) {
    const [component, field] = key.split('.');
    const property = schemas[component].properties[field];
    records.set(name, property.items ? { description: property.description, ...property.items } : property);
  }
  for (const [key, name] of Object.entries(inlineTokens)) {
    const [component, field] = key.split('.');
    tokens.set(name, schemas[component].properties[field]);
  }
  return { records, tokens, bases };
}

function refName(ref) {
  return ref.split('/').at(-1);
}

// Resolve the C# type and the expression that consumes its JSON value together.
// Every nested member, including a map value, uses the same reader as a root.
function binding(schema, key, depth = 0) {
  const ref = schema.$ref && refName(schema.$ref);
  const name = ref ?? inlineTokens[key] ?? (schema.properties && inlineModels[key]);
  if (tokens.has(name)) return { type: name, read: (value) => `new ${name}(JsonRead.String(${value}))` };
  if (records.has(name)) return { type: name, read: (value) => `Read${name}(${value})` };
  if (ref) return binding(componentSchemas[ref], key, depth);

  if (schema.anyOf) {
    const alternatives = schema.anyOf.filter((item) => item.type !== 'null');
    if (alternatives.length === 1) return binding(alternatives[0], key, depth);
    if (alternatives.every((item) => (item.$ref ? componentSchemas[refName(item.$ref)] : item).type === 'string')) {
      return binding({ type: 'string' }, key, depth);
    }
  }
  const kind = [].concat(schema.type ?? []).find((type) => type !== 'null');
  const scalar = { string: ['string', 'String'], integer: ['int', 'Integer'], number: ['double', 'Number'], boolean: ['bool', 'Boolean'] }[kind];
  if (scalar) return { type: scalar[0], read: (value) => `JsonRead.${scalar[1]}(${value})` };
  if (kind === 'array' || (kind === 'object' && typeof schema.additionalProperties === 'object')) {
    const list = kind === 'array';
    const item = binding(list ? schema.items : schema.additionalProperties, key, depth + 1);
    const variable = `item${depth}`;
    const type = list ? `IReadOnlyList<${item.type}>` : `IReadOnlyDictionary<string, ${item.type}>`;
    const read = (value) => `JsonRead.${list ? 'ElementList' : 'Map'}(${value}, ${variable} => ${item.read(variable)})`;
    return { type, read };
  }
  throw new Error(`Unsupported schema at ${key}: ${JSON.stringify(schema)}`);
}

const DOC_REPLACEMENTS = [
  [/\bSchemeEngine\.process\(\)\s*\/\s*SchemeEngine\.validate\(\)/g, 'the scheme processing operation'],
  [/\bGuideEngine\.evaluate\(\)/g, 'the guide evaluation operation'],
  [/\bAccessEngine\.check\(\)/g, 'the access-check operation'],
];

function neutralizeDocText(summary) {
  let text = summary;
  for (const [pattern, replacement] of DOC_REPLACEMENTS) {
    text = text.replace(pattern, replacement);
  }
  return text;
}

/**
 * Names in member descriptions that belong to the TypeScript engine or the
 * scheme document model rather than to anything a .NET caller holds, replaced
 * by what they mean on the wire.
 */
const MEMBER_DOC_REPLACEMENTS = [
  [/`SchemeEngine\.collectNotices\(\)`/g, 'the notices operation'],
  [/`RenderConfigDoc\.surfaces`/g, "the scheme's `render.surfaces`"],
];

/** Escape text for an XML doc comment. */
function escapeXmlDoc(text) {
  return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
}

/**
 * XML doc text for one generated member: the first paragraph of the
 * property's description in the contract, or null when the contract gives
 * none. The later paragraphs carry detail the contract's own reference states
 * in full; the first is what a caller needs at the point of use. Markdown code
 * spans and JSDoc links become <c> elements.
 *
 * @param {string | undefined} description - The property's schema description.
 * @returns {string | null}
 */
function memberDocText(description) {
  if (typeof description !== 'string' || description.trim() === '') return null;
  let text = description.split(/\n\s*\n/)[0].replace(/\s+/g, ' ').trim();
  for (const [pattern, replacement] of MEMBER_DOC_REPLACEMENTS) {
    text = text.replace(pattern, replacement);
  }
  text = neutralizeDocText(text);
  text = escapeXmlDoc(text);
  text = text.replace(/\s*\{@link\s+([^\s}]+)\s*\}\s*/g, ' <c>$1</c> ');
  text = text.replace(/`([^`]+)`/g, '<c>$1</c>');
  return text.replace(/<\/c> ([.,:;])/g, '</c>$1').replace(/ {2,}/g, ' ').trim();
}

/** C# value types a generated member can have; every other non-nullable type is a reference. */
const componentSchemas = readComponentSchemas(openapiText);
const { records, tokens, bases } = namedTypes(componentSchemas);
const VALUE_TYPES = new Set(['bool', 'double', 'int', 'JsonElement', ...tokens.keys()]);

/** C# keywords a member name can collide with once camel-cased into a parameter. */
const CSHARP_KEYWORDS = new Set([
  'abstract', 'as', 'base', 'bool', 'break', 'byte', 'case', 'catch', 'char', 'checked', 'class',
  'const', 'continue', 'decimal', 'default', 'delegate', 'do', 'double', 'else', 'enum', 'event',
  'explicit', 'extern', 'false', 'finally', 'fixed', 'float', 'for', 'foreach', 'goto', 'if',
  'implicit', 'in', 'int', 'interface', 'internal', 'is', 'lock', 'long', 'namespace', 'new', 'null',
  'object', 'operator', 'out', 'override', 'params', 'private', 'protected', 'public', 'readonly',
  'ref', 'return', 'sbyte', 'sealed', 'short', 'sizeof', 'stackalloc', 'static', 'string', 'struct',
  'switch', 'this', 'throw', 'true', 'try', 'typeof', 'uint', 'ulong', 'unchecked', 'unsafe',
  'ushort', 'using', 'virtual', 'void', 'volatile', 'while',
]);

/** Constructor parameter name for a PascalCase member. */
function parameterName(csName) {
  const name = csName.charAt(0).toLowerCase() + csName.slice(1);
  return CSHARP_KEYWORDS.has(name) ? `@${name}` : name;
}

/**
 * Emit one sealed record in the additive model shape. A member the contract
 * requires comes through the one public constructor and is read-only; a
 * reference-typed one refuses null. An optional member is a settable, nullable
 * property that starts null. A later contract that adds an optional member adds
 * a property and breaks no caller, and the shape builds from C# 7.3 on.
 */
function generateRecord(className, schema) {
  const fields = Object.entries(schema.properties);
  // A category qualifies a concept throughout the API.
  if (className === 'Assertion') fields.sort(([a], [b]) => Number(b === 'categoryId') - Number(a === 'categoryId'));
  const requiredFields = [];
  const optionalFields = [];
  for (const [key, property] of fields) {
    const required = schema.required?.includes(key) ?? false;
    const nullable = !required || isNullable(componentSchemas, property);
    const { type, read } = binding(property, className + '.' + key);
    const doc = memberDocText(property.description);
    if (!doc) throw new Error(`${className}.${key} has no description in the contract`);
    const csName = toPascalCase(key);
    const csType = type + (nullable ? '?' : '');
    const expression = nullable
      ? `JsonRead.Present(value, "${key}", out var v${csName}) ? ${read('v' + csName)} : null`
      : read(`value.GetProperty("${key}")`);
    (required ? requiredFields : optionalFields).push({ csName, csType, isReq: required, doc, expression });
  }

  const args = requiredFields.map(({ csName, expression }) => `            ${parameterName(csName)}: ${expression}`);
  const assignments = optionalFields.map(({ csName, expression }) => `            ${csName} = ${expression},`);
  const read = [`    internal static ${className} Read${className}(JsonElement value)`, '    {',
    `        JsonRead.RequireObject(value, "${className}");`];
  if (className === 'AccessRuleResult') {
    read.push('        JsonRead.RequireDenialReason(value);');
  }
  if (className === 'ContextSchemeDescriptor') {
    read.push('        JsonRead.RequireRoles(value);');
  }
  read.push(`        return new ${className}(${args.length ? '\n' + args.join(',\n') : ''})`);
  if (assignments.length) read.push('        {', ...assignments, '        }');
  read[read.length - 1] += ';';
  read.push('    }');
  readers.push(read.join('\n'));
  const lines = [];
  lines.push(`/// <summary>${memberDocText(schema.description)}</summary>`);
  lines.push(`public sealed record ${className}${bases.has(className) ? " : " + bases.get(className) : ""}`);
  lines.push('{');
  if (requiredFields.length > 0) {
    lines.push("    /// <summary>Creates the record from the members it requires.</summary>");
    for (const { csName, doc } of requiredFields) {
      lines.push(`    /// <param name="${parameterName(csName).replace('@', '')}">${doc}</param>`);
    }
    const parameters = requiredFields.map(({ csName, csType }) => `${csType} ${parameterName(csName)}`);
    lines.push(`    public ${className}(${parameters.join(', ')})`);
    lines.push('    {');
    for (const { csName, csType } of requiredFields) {
      const parameter = parameterName(csName);
      const checked = csType.endsWith('?') || VALUE_TYPES.has(csType)
        ? parameter
        : `${parameter} ?? throw new ArgumentNullException(nameof(${parameter}))`;
      lines.push(`        ${csName} = ${checked};`);
    }
    lines.push('    }');
    lines.push('');
  }
  [...requiredFields, ...optionalFields].forEach(({ csName, csType, isReq, doc }, i) => {
    if (i > 0) lines.push('');
    lines.push(`    /// <summary>${doc}</summary>`);
    lines.push(`    public ${csType} ${csName} { get; ${isReq ? '' : 'set; '}}`);
  });
  lines.push('}');
  return lines.join('\n');
}

function generateToken(name, schema) {
  const values = schema.enum ?? schema.anyOf.map((item) => item.const);
  const members = values.map((token) => {
    const property = { parse: 'Parsed', YYYYMMDD: 'Compact', 'YYYY-MM-DD': 'Hyphenated' }[token] ?? toPascalCase(token);
    const summary = memberDocText(schema.anyOf?.find((item) => item.const === token)?.description)
      ?? `The <c>${token}</c> token.`;
    return `    /// <summary>${summary}</summary>
    public static ${name} ${property} { get; } = new(${JSON.stringify(token)});`;
  });
  return `/// <summary>${memberDocText(schema.description)}</summary>
[JsonConverter(typeof(WireTokenJsonConverter<${name}>))]
public readonly struct ${name} : IEquatable<${name}>, IWireToken<${name}>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ${name}(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

${members.join('\n\n')}

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is ${values.map((value) => JSON.stringify(value)).join(' or ')};

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ${name} Parse(string value) => WireToken.Parse<${name}>(value, nameof(${name}));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ${name} result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(${name}));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(${name} other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ${name} other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(${name} left, ${name} right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(${name} left, ${name} right) => !left.Equals(right);

    string? IWireToken<${name}>.Token => _value;
    ${name} IWireToken<${name}>.FromToken(string value) => new(value);
}`;
}

function generateUnion(name, schema) {
  const { propertyName, mapping } = schema.discriminator;
  const variants = new Set(schema.oneOf.map((ref) => refName(ref.$ref)));
  const cases = Object.entries(mapping).map(([tag, ref]) => {
    const variant = refName(ref);
    if (!variants.has(variant)) throw new Error(`${name} discriminator references ${variant}`);
    return `            ${JSON.stringify(tag)} => Read${variant}(value),`;
  });
  // These reason tokens are open. A new reason can still describe a fact
  // or an output if the object identifies which it is.
  if (name === 'UnrepresentableValue') {
    cases.push('            _ when value.TryGetProperty("conceptId", out _) => ReadUnrepresentableFact(value),',
      '            _ when value.TryGetProperty("output", out _) => ReadUnrepresentableOutput(value),');
  }
  readers.push(`    internal static ${name} Read${name}(JsonElement value) =>
        JsonRead.String(value.GetProperty("${propertyName}")) switch
        {
${cases.join('\n')}
            _ => throw new JsonException("Unexpected ${propertyName} for ${name}."),
        };`);
  return `/// <summary>${memberDocText(schema.description)}</summary>
public abstract record ${name}
{
    private protected ${name}() { }
}`;
}

const readers = [];
const blocks = [];
for (const [name, schema] of tokens) blocks.push(generateToken(name, schema));
for (const [name, schema] of records) {
  blocks.push(schema.discriminator ? generateUnion(name, schema) : generateRecord(name, schema));
}
blocks.push(`internal static class WireReader
{
${readers.join('\n\n')}
}`);

const schemaFiles = fs.readdirSync(schemasDir).filter(f => f.endsWith('.json')).sort();
const schemaHash = createHash('sha256').update(openapiText);
for (const f of schemaFiles) schemaHash.update(fs.readFileSync(path.join(schemasDir, f)));
const schemasSha = schemaHash.digest('hex');

const genSha = createHash('sha256').update(fs.readFileSync(fileURLToPath(import.meta.url))).digest('hex');

const output = `// Code generated from the vendored contract@${schemasSha} by gen.mjs@${genSha}. DO NOT EDIT.
// Re-run via: make regen
#nullable enable

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EzClassify;

${blocks.join('\n\n')}
`;

/**
 * Read the `components.schemas` section of the vendored OpenAPI document.
 *
 * The document is written by one emitter in one YAML style: block mappings and
 * sequences, plain and double-quoted scalars, folded and literal block scalars,
 * and `[]`/`{}` for an empty collection. This reads that style and refuses
 * anything else, so a change in how the contract is written stops generation
 * instead of quietly reading it wrong. The generator stays free of a parser
 * dependency.
 *
 * @param {string} text - The OpenAPI document.
 * @returns {Record<string, object>} The component schemas by name.
 */
function readComponentSchemas(text) {
  const lines = text.split('\n');
  const start = lines.indexOf('  schemas:');
  if (start < 0) throw new Error('OpenAPI document has no components.schemas section');
  let end = start + 1;
  while (end < lines.length && (lines[end] === '' || lines[end].startsWith('    '))) end++;
  const body = lines.slice(start + 1, end);
  let i = 0;
  const indentOf = (line) => line.length - line.trimStart().length;
  const skipBlank = () => { while (i < body.length && body[i].trim() === '') i++; };

  function scalar(raw, indent) {
    if (raw === '>' || raw === '>-' || raw === '|' || raw === '|-') {
      const folded = raw.startsWith('>');
      const block = [];
      while (i < body.length && (body[i].trim() === '' || indentOf(body[i]) > indent)) {
        block.push(body[i].trim());
        i++;
      }
      while (block.length && block[block.length - 1] === '') block.pop();
      if (!folded) return block.join('\n');
      return block.join('\n').split(/\n{2,}/).map((p) => p.replace(/\n/g, ' ')).join('\n\n');
    }
    if (raw === '[]') return [];
    if (raw === '{}') return {};
    if (raw.startsWith('"')) return JSON.parse(raw);
    if (/^['&*!|>{[]/.test(raw)) throw new Error(`Unsupported OpenAPI YAML scalar: ${raw}`);
    return raw;
  }

  function node(indent) {
    skipBlank();
    if (i >= body.length || indentOf(body[i]) < indent) return null;
    if (body[i].slice(indent).startsWith('- ')) {
      const items = [];
      while (i < body.length && indentOf(body[i]) === indent && body[i].slice(indent).startsWith('- ')) {
        const rest = body[i].slice(indent + 2);
        if (/^[^"\s][^:]*:( |$)/.test(rest)) {
          // A mapping item: its first key sits on the dash line.
          body[i] = ' '.repeat(indent + 2) + rest;
          items.push(mapping(indent + 2));
        } else {
          i++;
          items.push(scalar(rest.trim(), indent));
        }
        skipBlank();
      }
      return items;
    }
    return mapping(indent);
  }

  function mapping(indent) {
    const out = {};
    while (i < body.length) {
      skipBlank();
      if (i >= body.length || indentOf(body[i]) !== indent) break;
      const line = body[i].slice(indent);
      const match = /^("(?:[^"\\]|\\.)*"|[^:]+):(?: (.*))?$/.exec(line);
      if (!match) throw new Error(`Unsupported OpenAPI YAML line: ${body[i]}`);
      const key = match[1].startsWith('"') ? JSON.parse(match[1]) : match[1];
      i++;
      out[key] = match[2] === undefined ? node(indent + 2) : scalar(match[2], indent);
    }
    return out;
  }

  return mapping(4);
}

/**
 * The component schemas every 2xx response body of the contract names, read
 * from the operation list: `$ref`s under a `"2xx":` response, whether the body
 * is the schema itself or the items of an array. The same document styles the
 * component reader accepts; an operation whose success response names no
 * component stops generation rather than going unchecked.
 */
function readResponseRoots(text) {
  const lines = text.split('\n');
  const start = lines.indexOf('paths:');
  if (start < 0) throw new Error('OpenAPI document has no paths section');
  const roots = new Set();
  let operation = null;
  let responseIndent = -1;
  let sawRef = true;
  const closeResponse = () => {
    if (!sawRef) throw new Error(`2xx response of ${operation} names no component schema`);
    responseIndent = -1;
  };
  for (let i = start + 1; i < lines.length; i++) {
    const line = lines[i];
    if (line.trim() === '') continue;
    const indent = line.length - line.trimStart().length;
    if (indent === 0) break;
    if (responseIndent >= 0 && indent <= responseIndent) closeResponse();
    const route = /^ {2}(\/\S*):$/.exec(line);
    if (route) operation = route[1];
    if (/^ {4}(get|post|put|patch|delete):$/.test(line)) operation = `${operation.split(' ')[0]} ${line.trim().slice(0, -1)}`;
    if (/^ {8}"2\d\d":$/.test(line)) {
      responseIndent = indent;
      sawRef = false;
      continue;
    }
    if (responseIndent >= 0) {
      const ref = /\$ref: "#\/components\/schemas\/(\w+)"/.exec(line);
      if (ref) {
        roots.add(ref[1]);
        sawRef = true;
      }
    }
  }
  if (responseIndent >= 0) closeResponse();
  return [...roots].sort();
}

/**
 * The shape of a schema as far as response checking needs it: the container
 * kind a value must have and the members an object requires, down through
 * references. Scalar nodes check the JSON type without restricting tokens to a closed vocabulary.
 */
function responseShape(schemas, schema) {
  if (!schema || typeof schema !== 'object') return null;
  if (schema.$ref) {
    const name = schema.$ref.split('/').at(-1);
    if (!schemas[name]) throw new Error(`OpenAPI reference to missing component: ${name}`);
    return { ref: name };
  }
  if (schema.discriminator) {
    const { propertyName, mapping } = schema.discriminator;
    const any = Object.entries(mapping).map(([tag, ref]) => ({
      shape: { ref: refName(ref) }, consts: [[propertyName, tag]],
    }));
    return { any };
  }
  if (schema.allOf) throw new Error('allOf is not supported by the response shape generator');
  const alternatives = schema.anyOf ?? schema.oneOf;
  if (alternatives) {
    const present = alternatives.filter((item) => item.type !== 'null');
    if (present.length === 1) return responseShape(schemas, present[0]);
    if (present.every((item) => (item.$ref ? schemas[refName(item.$ref)] : item).type === 'string')) {
      return { primitive: 'string' };
    }
    throw new Error('A response union needs a discriminator or a common scalar type');
  }
  const types = [].concat(schema.type ?? []);
  if (types.includes('array')) return { arr: responseShape(schemas, schema.items) };
  if (types.includes('object') || schema.properties) {
    const members = Object.entries(schema.properties ?? {})
      .map(([name, property]) => [name, responseShape(schemas, property)])
      .filter(([, shape]) => shape !== null);
    const additional = typeof schema.additionalProperties === 'object'
      ? responseShape(schemas, schema.additionalProperties)
      : null;
    const required = schema.required ?? [];

    if (additional !== null && !schema.properties) return { map: additional };
    if (additional !== null) throw new Error('A schema with both properties and structured additionalProperties is not supported by the response shape generator');
    return {
      obj: {
        required,
        nullable: required.filter((name) => isNullable(schemas, schema.properties?.[name])),
        members,
      },
    };
  }
  const primitive = types.find((type) => type !== 'null');
  if (!['string', 'integer', 'number', 'boolean'].includes(primitive))
    throw new Error(`Unsupported response shape: ${JSON.stringify(schema)}`);
  return { primitive };
}

/** Whether a schema admits JSON null as a value of its own. */
function isNullable(schemas, schema) {
  if (!schema) return false;
  if (schema.$ref) return isNullable(schemas, schemas[schema.$ref.split('/').at(-1)]);
  if ([].concat(schema.type ?? []).includes('null')) return true;
  return (schema.anyOf ?? schema.oneOf ?? []).some((alternative) => isNullable(schemas, alternative));
}

const csString = (value) => JSON.stringify(value);

function shapeSource(shape) {
  if (shape.primitive) return `ShapeNode.${toPascalCase(shape.primitive)}`;
  if (shape.ref) return `ShapeNode.Ref(${csString(shape.ref)})`;
  if (shape.arr !== undefined) return `ShapeNode.Arr(${shape.arr === null ? 'null' : shapeSource(shape.arr)})`;
  if (shape.map) return `ShapeNode.Map(${shapeSource(shape.map)})`;
  if (shape.any) {
    const alternatives = shape.any.map(({ shape: alternative, consts }) =>
      `(${shapeSource(alternative)}, ${consts.length ? `new[] { ${consts.map(([name, value]) => `(${csString(name)}, ${csString(value)})`).join(', ')} }` : 'null'})`);
    return `ShapeNode.Any(${alternatives.join(', ')})`;
  }
  const { required, nullable, members } = shape.obj;
  const parts = [`required: ${csString(required.join(' '))}`];
  if (nullable.length) parts.push(`nullable: ${csString(nullable.join(' '))}`);
  if (members.length) {
    parts.push(`members: new[] { ${members.map(([name, member]) => `(${csString(name)}, ${shapeSource(member)})`).join(', ')} }`);
  }
  return `ShapeNode.Obj(${parts.join(', ')})`;
}

/**
 * The generated table of response shapes: for every component schema reachable
 * from a success response, the members it requires and the containers it
 * holds. `ResponseCheck` walks it so a body missing a member the contract
 * requires, at any depth, is refused before a parser reads it. The table is
 * derived from the `required` lists and nothing else; no schema or member is
 * named by hand.
 */
function emitResponseShapes(schemas) {
  const reachable = new Set();
  const visit = (schema) => {
    if (!schema || typeof schema !== 'object') return;
    if (schema.$ref) {
      const name = schema.$ref.split('/').at(-1);
      if (reachable.has(name)) return;
      reachable.add(name);
      visit(schemas[name]);
      return;
    }
    for (const property of Object.values(schema.properties ?? {})) visit(property);
    visit(schema.items);
    if (typeof schema.additionalProperties === 'object') visit(schema.additionalProperties);
    for (const alternative of [...(schema.anyOf ?? []), ...(schema.oneOf ?? []), ...(schema.allOf ?? [])]) visit(alternative);
  };
  for (const root of [...readResponseRoots(openapiText), "ErrorResponse"]) visit({ $ref: `#/components/schemas/${root}` });
  const entries = [...reachable].sort().flatMap((name) => {
    const shape = responseShape(schemas, schemas[name]);
    return shape === null ? [] : [`        [${csString(name)}] = ${shapeSource(shape)},`];
  });
  return `
/// <summary>
/// The shape of every component schema a success response can carry, generated
/// from the contract's <c>required</c> lists. <see cref="ResponseCheck"/> reads it.
/// </summary>
internal static class ResponseShapes
{
    internal static readonly IReadOnlyDictionary<string, ShapeNode> Components = new Dictionary<string, ShapeNode>
    {
${entries.join('\n')}
    };
}
`;
}



// The response shape table is the second generated file, written beside the
// schema-driven records.
const shapesBody = emitResponseShapes(componentSchemas);
const shapesHash = createHash('sha256').update(openapiText).update(shapesBody).digest('hex');
const shapesPath = path.join(path.dirname(outputFile), 'ResponseShapes.g.cs');
const generatedFiles = new Map([
  [outputFile, output],
  [
    shapesPath,
    `// Code generated from the canonical OpenAPI contract (${shapesHash}) by gen.mjs@${genSha}. DO NOT EDIT.\n// Re-run via: make regen\n#nullable enable\n\nusing System.Collections.Generic;\n\nnamespace EzClassify;\n${shapesBody}`,
  ],
]);

let stale = false;
for (const [targetPath, content] of generatedFiles) {
  if (mode === '--check') {
    if (!fs.existsSync(targetPath) || fs.readFileSync(targetPath, 'utf8') !== content) {
      console.error(`STALE: ${targetPath}`);
      stale = true;
    }
    continue;
  }
  fs.mkdirSync(path.dirname(targetPath), { recursive: true });
  fs.writeFileSync(targetPath, content, 'utf8');
  console.log(`Generated ${targetPath}`);
}

if (stale) {
  console.error('Generated C# sources are stale. Run make regen.');
  process.exit(1);
}

if (mode === '--check') {
  console.log(`Verified ${generatedFiles.size} committed generated C# sources.`);
}
