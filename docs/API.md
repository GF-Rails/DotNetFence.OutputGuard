# DotNetFence OutputGuard API

Copyright (c) 2026 DotNetFence. All rights reserved.

OutputGuard inspects a raw model response (plain text or JSON) after the model answers and before it is shown to a user or parsed into C# objects. It detects known patterns and reduces risk. It is deterministic and rule based, with no network calls during evaluation.

Core public types are in the namespace `DotNetFence.OutputGuard`. The DI extension remains in `DotNetFence.OutputGuard.DependencyInjection`, but is compiled into `DotNetFence.OutputGuard.dll`.

## Options are fixed at construction

OutputGuard copies its options when you create it, and validates them at that point. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new OutputGuard from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

## OutputGuard

One instance is safe for concurrent use. Blocked content returns `Decision.Blocked`. Null arguments and invalid options can throw exceptions; asynchronous cancellation throws `OperationCanceledException`.

### Constructors

| Constructor | Parameters | Throws | Description |
|---|---|---|---|
| OutputGuard() | none | none | Creates a guard with the default options. |
| OutputGuard(OutputGuardOptions) | options | ArgumentNullException, ArgumentException | Validates the options and keeps its own copy. Later changes to the options object do not affect the guard. |

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| Options | OutputGuardOptions | validated copy | A copy for inspection. Changing it does not affect the guard. |

### Methods

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| Evaluate | string output, OutputContext? context = null | OutputEvaluationResult | ArgumentNullException | Evaluates plain text on the calling thread. |
| EvaluateAsync | string output, OutputContext? context = null, CancellationToken cancellationToken = default | Task&lt;OutputEvaluationResult&gt; | ArgumentNullException, OperationCanceledException | Evaluates plain text. The token is checked between stages. |
| Evaluate&lt;T&gt; | string rawJson, OutputContext? context = null | OutputEvaluationResult&lt;T&gt; | ArgumentNullException | Evaluates a JSON response and deserializes it to `T` when allowed. `T` must be a class. Same result as `EvaluateJson&lt;T&gt;`. |
| EvaluateAsync&lt;T&gt; | string rawJson, OutputContext? context = null, CancellationToken cancellationToken = default | Task&lt;OutputEvaluationResult&lt;T&gt;&gt; | ArgumentNullException, OperationCanceledException | Asynchronous version of `Evaluate&lt;T&gt;`. `T` must be a class. Same result as `EvaluateJsonAsync&lt;T&gt;`. |
| EvaluateJson&lt;T&gt; | string rawJson, OutputContext? context = null | OutputEvaluationResult&lt;T&gt; | ArgumentNullException | Evaluates a JSON response and deserializes it with reflection based serialization. |
| EvaluateJson&lt;T&gt; | string rawJson, JsonTypeInfo&lt;T&gt; typeInfo, OutputContext? context = null | OutputEvaluationResult&lt;T&gt; | ArgumentNullException | Same, with the given type info (trimming and AOT safe). |
| EvaluateJsonAsync&lt;T&gt; | string rawJson, OutputContext? context = null, CancellationToken cancellationToken = default | Task&lt;OutputEvaluationResult&lt;T&gt;&gt; | ArgumentNullException, OperationCanceledException | Asynchronous version of `EvaluateJson&lt;T&gt;`. |
| EvaluateJsonAsync&lt;T&gt; | string rawJson, JsonTypeInfo&lt;T&gt; typeInfo, OutputContext? context = null, CancellationToken cancellationToken = default | Task&lt;OutputEvaluationResult&lt;T&gt;&gt; | ArgumentNullException, OperationCanceledException | Asynchronous version with type info. |

### ClaimsPrincipal extensions

Import `DotNetFence.OutputGuard` to pass a `ClaimsPrincipal? user` directly in place of `OutputContext` to each method above, including the `JsonTypeInfo<T>` variants (place `user` after `typeInfo`). These are extension methods; existing context calls and untyped null context arguments retain their existing resolution. Async variants accept `CancellationToken cancellationToken = default` after the user. A typed null or anonymous principal is anonymous. The extensions use `OutputContext.FromPrincipal`; use an explicit context to supply a correlation id, session id or properties.

The stages run in this order: bounds and normalization, prompt and canary leak, links and active content, personal data and secrets, your optional policy, audit. A block stops the pipeline after the current stage. Timeouts and internal errors fail closed.

## Results

### OutputEvaluationResult

| Property | Type | Default | Description |
|---|---|---|---|
| Decision | Decision | none | Pass, Redacted or Blocked. The most severe finding wins. |
| IsAllowed | bool | none | True when the decision is not Blocked. |
| SanitizedText | string? | none | The cleaned text. Null when the response is blocked. |
| Findings | IReadOnlyList&lt;OutputFinding&gt; | none | Every rule match. |
| RuleCodes | IReadOnlyList&lt;string&gt; | none | The distinct rule codes, sorted in ordinal order. |
| PolicyModified | bool | false | True when your policy replaced text. |
| CorrelationId | string | generated | Identifies the call. Taken from the context when set. |
| Elapsed | TimeSpan | none | Time spent evaluating. |

### OutputEvaluationResult&lt;T&gt;

Inherits everything from `OutputEvaluationResult`.

| Property | Type | Default | Description |
|---|---|---|---|
| Value | T? | default(T) | The deserialized value. When blocked, it is `default(T)`: null for reference and nullable types, or the default value for a non-nullable value type. |

### OutputFinding

Findings produced by OutputGuard do not include matched values. They report the rule and location, and may include a generic message, JSON Pointer, masked preview and SHA-256 hash. Caller-created findings can contain caller-supplied values.

| Property | Type | Default | Description |
|---|---|---|---|
| RuleCode | string | none | The rule code, for example OUT007. |
| Stage | OutputStage | none | The pipeline stage that produced the finding. |
| Severity | Severity | none | Info, Warning or Block. |
| Message | string | none | A generic message for findings produced by OutputGuard; caller-created findings can supply arbitrary text. |
| Action | FindingAction | none | None, Stripped, Redacted or Blocked. |
| Offset | int | -1 | The offset in the normalized text, or -1 when it does not apply. |
| Length | int | 0 | The length of the match. |
| JsonPointer | string? | null | The JSON Pointer of the string value. Set only for JSON input. |
| MaskedPreview | string? | null | For findings produced by OutputGuard, a partial masked preview such as ****-1234. Caller-created values are unrestricted. |
| MatchSha256 | string? | null | The hex SHA-256 of the matched value. |

### OutputContext

Caller details for one evaluation.

| Property | Type | Default | Description |
|---|---|---|---|
| CorrelationId | string? | null | Ties the evaluation to your own request id. |
| UserId | string? | null | Available to your policy and used for audit caller identification. Hashed in audit events by default, or written as-is when `AuditCallerIdMode` is `Raw`. |
| SessionId | string? | null | Your session id, available to your policy. It is not included in OutputGuard-generated audit events. |
| Properties | IReadOnlyDictionary&lt;string, string&gt;? | null | Extra values for your policy. |
| Text | string | empty | The sanitized text. Read-only, filled before your policy runs. |
| Findings | IReadOnlyList&lt;OutputFinding&gt; | empty | The findings so far. Read-only, filled before your policy runs. |
| IsJson | bool | false | True for JSON input. Read-only, filled before your policy runs. |

### PolicyDecision

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| Allow | none | PolicyDecision | none | Lets the text through. |
| Block | string reason | PolicyDecision | none | Blocks the response (OUT011). |
| Redact | string replacementText, string reason | PolicyDecision | ArgumentNullException | Replaces the text. The replacement is not re-scanned by the earlier stages. |

| Property | Type | Default | Description |
|---|---|---|---|
| IsBlocked | bool | none | True for a block. |
| ReplacementText | string? | null | The replacement text, when set. |
| Reason | string? | null | The reason given. |

## OutputGuardOptions

Set the properties, then pass the object to the `OutputGuard` constructor.

### Bounds and normalization

| Property | Type | Default | Description |
|---|---|---|---|
| MaxChars | int | 100000 | Longest accepted response in characters. |
| MaxBytes | int | 400000 | Longest accepted response in UTF-8 bytes. |
| ControlCharacters | StripOrBlock | Strip | What to do with disallowed control characters. |
| UnicodeNormalization | NormalizeOrBlock | Normalize | What to do with text that is not normalized. |

### Canary and system prompt leak

| Property | Type | Default | Description |
|---|---|---|---|
| CanaryTokens | List&lt;string&gt; | empty | Marker strings planted in your prompt. A response containing one is blocked. |
| SystemPrompt | string? | null | The confidential system prompt. Only n-gram hashes are kept. A prompt shorter than MinSystemPromptLength turns the check off. |
| NgramSize | int | 8 | Words per n-gram. |
| MinLeakSpanWords | int | 12 | Shortest copied span that counts as a leak. |
| MinSystemPromptLength | int | 200 | Shortest system prompt that is checked. |

### Links and active content

| Property | Type | Default | Description |
|---|---|---|---|
| AllowedHosts | List&lt;string&gt; | empty | Hosts that links may point to. |
| AllowSubdomains | bool | false | Also allow subdomains of the allowed hosts. |
| AllowRelativeLinks | bool | true | Allow relative links. |
| AllowMailto | bool | true | Allow mailto links. |
| AllowHtml | bool | false | Allow HTML. |
| ActiveContent | StripOrBlock | Strip | What to do with scripts and similar active content. |
| Links | StripOrBlock | Strip | What to do with links to hosts that are not allowed. |
| MaxQueryChars | int | 256 | Longest accepted URL query string. |
| MinEncodedPayloadChars | int | 32 | Shortest encoded payload in a URL that counts as suspicious. |
| UrlPayload | StripOrBlockOrOff | Strip | What to do with suspicious URL payloads. |

### Personal data and secrets

| Property | Type | Default | Description |
|---|---|---|---|
| Ssn | SensitiveDataAction | Redact | Social security numbers. |
| CreditCard | SensitiveDataAction | Redact | Credit card numbers. |
| Email | SensitiveDataAction | Off | Email addresses. |
| Phone | SensitiveDataAction | Off | Phone numbers. |
| DateOfBirth | SensitiveDataAction | Off | Dates of birth. |
| Secrets | RedactOrBlock | Block | Known secret formats such as cloud keys, tokens, connection strings and private keys. |
| BearerTokens | SensitiveDataAction | Redact | HTTP authorization credentials. |
| MaskFactory | Func&lt;string, string&gt;? | null | Supplies a custom mask by category tag; takes priority over MaskStyle and MaskText. |
| MaskText | string? | null | Replacement used when no style or factory was explicitly selected; null uses labeled masks. |
| MaskStyle | MaskStyle | Labeled | Select labeled or formatted masks; an explicitly selected style takes priority over MaskText. |
| SsnShowLastFour | bool | false | Keep the last four digits of a formatted SSN. |

### Your policy

| Property | Type | Default | Description |
|---|---|---|---|
| Policy | Func&lt;OutputContext, PolicyDecision&gt;? | null | Your own rule. Ignored when PolicyAsync is set. |
| PolicyAsync | Func&lt;OutputContext, CancellationToken, Task&lt;PolicyDecision&gt;&gt;? | null | Your own asynchronous rule. Takes priority over Policy. |
| PolicyTimeout | TimeSpan | 2 seconds | A policy that is too slow, throws or returns null blocks the response (OUT012). |

### JSON

| Property | Type | Default | Description |
|---|---|---|---|
| MaxJsonDepth | int | 32 | Deepest accepted nesting. |
| RejectUnknownProperties | bool | false | Block JSON properties that `T` does not have. |
| StringLengthUnit | StringLengthUnit | Utf16CodeUnits | The unit for string length checks. |
| JsonSerializerOptions | JsonSerializerOptions | web defaults | Used for reflection-based deserialization. The guard clones the options at construction. Overloads supplied with `JsonTypeInfo<T>` use that type information for deserialization. |

### Audit and timeouts

| Property | Type | Default | Description |
|---|---|---|---|
| AuditLog | IAuditLog | NullAuditLog.Instance | Where audit events go. |
| AuditErrorHandler | Action&lt;Exception&gt;? | null | Called when the audit log throws. The response is still evaluated. |
| AuditCallerIdMode | AuditCallerIdMode | Hashed | How the caller id is written to audit events: Hashed (lowercase hexadecimal SHA-256, or HMAC-SHA256 with the key) or Raw. |
| AuditCallerIdKey | string? | null | The optional key for hashed caller ids. Without it a plain SHA-256 hash is used. |
| RegexTimeout | TimeSpan | 250 milliseconds | A scan that exceeds it blocks the response (OUT016). |

### Methods

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| AddSchema&lt;T&gt; | Action&lt;JsonSchemaRules&lt;T&gt;&gt; configure | void | ArgumentNullException | Sets schema rules for the top-level properties of `T` in code. The attributes below do the same on the class itself. |

## JSON schema attributes

Put these on public properties or fields of the type you pass to `Evaluate<T>` or the reflection-based `EvaluateJson<T>` overloads. Checks apply to the top-level JSON object. A violation blocks the response (OUT015) and the finding carries the JSON pointer.

The `JsonTypeInfo<T>` overloads do not inspect these attributes. Use `AddSchema<T>` for schema checks with those overloads; fluent rules also apply to reflection-based overloads.

| Attribute | Parameters | Applies to | Description |
|---|---|---|---|
| OutputRequired | none | property or field | The property must be present and not null. |
| OutputRange | double min, double max | property or field | The number must be within the range. |
| OutputStringLength | int min, int max | property or field | The string length must be within the range. |
| OutputCollectionSize | int min, int max | property or field | The number of items must be within the range. |
| OutputAllowedValues | params object?[] values | property or field | The value must be one of the listed values. |

| Property | Type | Default | Description |
|---|---|---|---|
| OutputRangeAttribute.Min / Max | double | constructor values | Inclusive lower and upper numeric bounds. |
| OutputStringLengthAttribute.Min / Max | int | constructor values | Inclusive lower and upper string length bounds. |
| OutputCollectionSizeAttribute.Min / Max | int | constructor values | Inclusive lower and upper item-count bounds. |
| OutputAllowedValuesAttribute.Values | object?[] | constructor values | The allowed values. |

### JsonSchemaRules&lt;T&gt;

The object passed to the `configure` action of `AddSchema<T>`. Each method returns the same `JsonSchemaRules<T>`, so calls can be chained. A violation blocks the response (OUT015).

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Required<TProp>` | `Expression<Func<T, TProp>> property` | `JsonSchemaRules<T>` | `ArgumentNullException`, `ArgumentException` | The property must be present and not null. `property` must select a property or field. |
| `Range<TProp>` | `Expression<Func<T, TProp>> property`, `double min`, `double max` | `JsonSchemaRules<T>` | `ArgumentNullException`, `ArgumentException` | The numeric property must be within the range. `TProp` must be a value type. |
| `StringLength` | `Expression<Func<T, string?>> property`, `int min`, `int max` | `JsonSchemaRules<T>` | `ArgumentNullException`, `ArgumentException` | The string length must be within the range. |
| `CollectionSize<TProp>` | `Expression<Func<T, TProp>> property`, `int min`, `int max` | `JsonSchemaRules<T>` | `ArgumentNullException`, `ArgumentException` | The number of items must be within the range. `TProp` must implement `IEnumerable`. |
| `AllowedValues<TProp>` | `Expression<Func<T, TProp>> property`, `params TProp[] values` | `JsonSchemaRules<T>` | `ArgumentNullException`, `ArgumentException` | The value must be one of the listed values. A null `values` array throws; an empty array is accepted and allows no values. |

## Audit

| Type | Member | Description |
|---|---|---|
| IAuditLog | Write(AuditEvent) | Your audit destination. A thrown exception never changes a decision. |
| IAuditLog | WriteAsync(AuditEvent, CancellationToken) | Asynchronous path. The default calls Write. |
| NullAuditLog | Instance | Discards every event. This is the default. |
| DelegateAuditLog | DelegateAuditLog(Action&lt;AuditEvent&gt; write, Func&lt;AuditEvent, CancellationToken, ValueTask&gt;? writeAsync = null) | Passes every event to a delegate. |

### AuditEvent

OutputGuard-generated audit events never carry the raw response text or matched values. Caller-created events may contain arbitrary caller-supplied values in their fields; callers are responsible for what they include.

| Property | Type | Default | Description |
|---|---|---|---|
| Type | AuditEventType | Unknown | Decision or Finding. |
| Component | string | empty | The component name, `OutputGuard`. |
| CallerId | string | empty | The user id as a lowercase hexadecimal hash by default (`AuditCallerIdMode.Hashed`, keyed with `AuditCallerIdKey` when set), the plain id in `Raw` mode, or `anonymous`. |
| CorrelationId | string | empty | The same value for every event from one call. |
| TimestampUtc | DateTimeOffset | none | When the event happened. |
| Duration | TimeSpan | none | Time spent so far in the call. |
| Message | string? | null | Optional text. OutputGuard-generated messages do not contain response or matched text; caller-supplied messages may contain arbitrary text. |
| TenantId | string | empty | Tenant field for a manually created event. OutputGuard does not populate it from a principal. |
| RuleIds | IReadOnlyList&lt;string&gt; | empty | OutputGuard-generated events use rule codes; caller-created events may contain arbitrary values. |
| Details | IReadOnlyDictionary&lt;string, string&gt; | empty | Extra named values. OutputGuard-generated events use codes and identifiers only; caller-created events may contain arbitrary values. |
| Decision | Decision | none | The decision of the call. |
| Stage | OutputStage? | null | The stage of a finding. |
| RuleCode | string? | null | The rule code of a finding. |
| Offset | int | none | The offset of a finding, or -1. |
| Length | int | none | The length of a finding. |
| JsonPointer | string? | null | The JSON pointer of a finding. |
| MatchSha256 | string? | null | The hex SHA-256 of the matched value. |
| InputLength | int | none | The length of the response. |
| InputSha256 | string | empty | The hex SHA-256 of the response. |

### OutputContext.FromPrincipal

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `FromPrincipal` (static) | `ClaimsPrincipal? user`, `string? correlationId = null` | `OutputContext` | none | Builds a context from a signed-in user. `UserId` comes from the name identifier claim (or the name) and is null for an anonymous or null principal. The correlation id is kept. |

### DotNetFenceUser

Builds a `ClaimsPrincipal` for a customer whose own user type is not already a `ClaimsPrincipal`. It stores nothing. Pass the result directly to an evaluation, or to `OutputContext.FromPrincipal` when you need an explicit context.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Create` (static) | `string? userId = null`, `string? tenantId = null`, `IEnumerable<string>? roles = null` | `ClaimsPrincipal` | none | Creates the principal. A null, empty or blank `userId` gives an anonymous principal with no claims. Otherwise the user is signed in, with name and name identifier claims set to `userId`, a `TenantId` claim when `tenantId` is not blank, and one role claim for each entry in `roles`. |

`DotNetFenceClaims.TenantId` is the constant for the `TenantId` claim name.

### AuditLog

An `IAuditLog` that writes events to a file, one line per event. You give it a file path, pass it to `OutputGuard`, and read the entries back with its own methods. By default it is a plain log. With `tamperEvident: true`, each line is chained to the previous one with a SHA-256 hash. `Verify` checks the remaining chain, but cannot detect removal of the final entries without an independently stored checkpoint. The unkeyed chain is not immutable or tamper-proof: someone able to rewrite the log can recompute it. An optional 32-byte key encrypts every line with AES-GCM.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AuditLog` (constructor) | `string filePath`, `AuditLogMode mode = AuditLogMode.Append`, `bool tamperEvident = false`, `byte[]? encryptionKey = null` | n/a | `ArgumentNullException` for a null path; `ArgumentException` for an empty or whitespace path or a key not 32 bytes; I/O or access exceptions in `Create` mode | Creates the log. `mode` defaults to `Append`, `tamperEvident` to `false` and `encryptionKey` to `null`. The file is created when the first event is written. In `Create` mode an existing file is deleted at construction. |
| `Write` | `string message` | `void` | `ArgumentNullException` | Adds a note of your own to the log. |
| `Write` | `AuditEvent auditEvent` | `void` | `ArgumentNullException`; `InvalidOperationException` when an existing file cannot be read; I/O exceptions when writing | Appends one event. `OutputGuard` calls this for you. |
| `Read` | none | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` when an entry cannot be decoded; I/O exceptions | Returns every entry, oldest first. |
| `Read` | `AuditEventType type` | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` when an entry cannot be decoded; I/O exceptions | Returns the entries of one type, oldest first. |
| `Find` | `string text` | `IReadOnlyList<AuditEntry>` | `ArgumentNullException`, `ArgumentException` for empty text, `InvalidOperationException` when an entry cannot be decoded; I/O exceptions | Returns entries whose text contains the given text, ignoring case. Whitespace-only text is accepted. |
| `Get` | `long number` | `AuditEntry?` | `InvalidOperationException` when an entry cannot be decoded; I/O exceptions | Returns the entry with the given number, or `null` when there is none. |
| `First` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` for a negative count, `InvalidOperationException` when an entry cannot be decoded; I/O exceptions | Returns the oldest entries, oldest first. |
| `Last` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` for a negative count, `InvalidOperationException` when an entry cannot be decoded; I/O exceptions | Returns the newest entries, oldest of them first. |
| `Count` | none | `int` | `InvalidOperationException` when an entry cannot be decoded; I/O exceptions | Returns the number of entries. |
| `Verify` | none | `bool` | none | Checks the remaining chain and returns false if verification fails, the file is missing or the log is not tamper-evident. A valid remaining chain does not prove that the end of the log has not been removed. |

| Value of `AuditLogMode` | Description |
|---|---|
| `Append` | Adds to an existing file and continues its numbering. This is the default. |
| `Create` | Starts a new, empty file. An existing file is replaced. |

### AuditEntry

The `AuditEntry` objects returned by `AuditLog.Read`, `Find`, `Get`, `First` and `Last`.

| Property of `AuditEntry` | Type | Default | Description |
|---|---|---|---|
| `Number` | `long` | none | The sequence number of the entry, starting at 1. |
| `TimeUtc` | `DateTimeOffset` | none | When the event happened. |
| `Component` | `string` | none | The DotNetFence component that wrote the event. |
| `Type` | `string` | none | What happened. |
| `CallerId` | `string` | none | The signed-in user as written to the log, or `anonymous`. |
| `CorrelationId` | `string` | none | The same value for every event from one call. |
| `DurationMs` | `double` | none | The time spent so far in the call, in milliseconds. |
| `TenantId` | `string` | none | The tenant, or blank. |
| `RuleIds` | `IReadOnlyList<string>` | none | The rule codes behind the event. |
| `Details` | `IReadOnlyDictionary<string, string>` | none | Extra named values that only one component has. |
| `Message` | `string?` | none | Optional plain text about the event. |

`AuditEntry.ToString()` returns the entry as one readable line.

OutputGuard-generated events do not carry response text or matched values. Caller-created events and notes may contain caller-supplied values, which `AuditLog` writes to the file.

## Dependency injection

The methods are extension methods on `IServiceCollection` in the static class `OutputGuardServiceCollectionExtensions` (namespace `DotNetFence.OutputGuard.DependencyInjection`). They are included in `DotNetFence.OutputGuard.dll`; a separate DI DLL is no longer distributed. NuGet declares the Microsoft abstractions dependency for the selected target framework, but does not bundle Microsoft assemblies.

Direct-DLL users whose host does not already provide `Microsoft.Extensions.DependencyInjection.Abstractions` should run `dotnet add package Microsoft.Extensions.DependencyInjection.Abstractions --version 8.0.2` for .NET 8 or `dotnet add package Microsoft.Extensions.DependencyInjection.Abstractions --version 10.0.12` for .NET 10. When upgrading from a release with a separate DI DLL, rebuild against the new release and remove the manual reference to `DotNetFence.OutputGuard.DependencyInjection.dll`; the namespace and extension method names remain unchanged.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| AddOutputGuard | this IServiceCollection services | IServiceCollection | ArgumentNullException | Registers one shared OutputGuard with the default options. A registered OutputGuardOptions or IAuditLog is used. |
| AddOutputGuard | this IServiceCollection services, Action&lt;OutputGuardOptions&gt;? configure | IServiceCollection | ArgumentNullException | Same, and runs the configure action once, the first time the options are requested. |

## Constructors and remaining public methods

Public constructors and convenience methods that are not listed in the earlier sections are listed separately here.

| Type / Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `OutputGuardOptions` (constructor) | none | n/a | none | Creates an options object with the documented defaults. |
| `OutputFinding` (constructor) | `string ruleCode`, `OutputStage stage`, `Severity severity`, `string message`, `FindingAction action`, `int offset = -1`, `int length = 0`, `string? jsonPointer = null`, `string? maskedPreview = null`, `string? matchSha256 = null` | n/a | none | Creates a finding from the supplied values. |
| `AuditEntry` (constructor) | `long Number`, `DateTimeOffset TimeUtc`, `string Component`, `string Type`, `string CallerId`, `string CorrelationId`, `double DurationMs`, `string TenantId`, `IReadOnlyList<string> RuleIds`, `IReadOnlyDictionary<string, string> Details`, `string? Message` | n/a | none | Creates one audit entry returned from the file log. |
| `OutputGuardLicenseException` (constructor) | `string message` | n/a | none | Creates the exception and sets `Code` to `OUTL001`. |
| `OutputRangeAttribute` (constructor) | `double min`, `double max` | n/a | none | Limits a numeric property to the inclusive range. |
| `OutputStringLengthAttribute` (constructor) | `int min`, `int max` | n/a | none | Limits a string property's length to the inclusive range. |
| `OutputCollectionSizeAttribute` (constructor) | `int min`, `int max` | n/a | none | Limits a collection property's item count to the inclusive range. |
| `OutputAllowedValuesAttribute` (constructor) | `params object?[] values` | n/a | none | Lists values accepted for a property or field. |
| `AuditEntry.ToString` | none | `string` | none | Returns the entry as one readable line. |
| `AuditCallerId.Format` | `string callerId`, `AuditCallerIdMode mode`, `string? key = null` | `string` | none | Returns raw caller ID text in `Raw` mode. In `Hashed` mode it returns HMAC-SHA256 hex with `key`, or plain SHA-256 hex without it. |
| `OutputGuardOptions.AddSchema<T>` | `Action<JsonSchemaRules<T>> configure` | `void` | `ArgumentNullException` | Installs fluent schema rules for top-level properties of `T`. |
| `OutputGuardOptions.GetPiiBehavior` | `PiiCategory category` | `SensitiveDataAction` | none | Returns the configured behavior for a PII category. Unrecognized category values return `Off`. |
| `IAuditLog.Write` | `AuditEvent auditEvent` | `void` | implementation-defined | Synchronous audit sink method. Exceptions are handled by `AuditErrorHandler` and do not change the decision. |
| `IAuditLog.WriteAsync` | `AuditEvent auditEvent`, `CancellationToken cancellationToken = default` | `ValueTask` | implementation-defined | Asynchronous audit sink method. The default implementation calls `Write`. |
| `DelegateAuditLog` (constructor) | `Action<AuditEvent> write`, `Func<AuditEvent, CancellationToken, ValueTask>? writeAsync = null` | n/a | `ArgumentNullException` | Creates an audit sink backed by delegates. |
| `DelegateAuditLog.Write` | `AuditEvent auditEvent` | `void` | delegate exception | Sends the event to the synchronous delegate. |
| `DelegateAuditLog.WriteAsync` | `AuditEvent auditEvent`, `CancellationToken cancellationToken = default` | `ValueTask` | delegate exception | Sends the event to the asynchronous delegate when present; otherwise calls the synchronous delegate. |
| `NullAuditLog.Write` | `AuditEvent auditEvent` | `void` | none | Discards the event. |
| `DotNetFenceUser.Create` | `string? userId = null`, `string? tenantId = null`, `IEnumerable<string>? roles = null` | `ClaimsPrincipal` | none | Creates an anonymous principal for a blank user ID, or a signed-in principal with name, name identifier, optional tenant and role claims. |
| `DotNetFenceInfo.Report` | none | `string` | none | Returns product, version, company, copyright, runtime, license status and loaded component library versions. |
| `DotNetFenceLicense.Tag` | `string message` | `string` | none | Returns `message` unchanged. |
| `DotNetFenceLicense.TryActivate` | `string licenseKey`, `out string message` | `bool` | none | No-op activation for the free component. Always returns `true` and writes a no-key-needed message. |
| `DotNetFenceLicense.TryDeactivate` | `string licenseKey`, `out string message` | `bool` | none | No-op deactivation for the free component. Always returns `true` and writes a no-key-needed message. |
| `DotNetFenceLicense.TryDeactivate` | `out string message` | `bool` | none | Parameterless deactivation overload for the free component. Always returns `true` and writes a no-key-needed message. |

## Enums

| Enum | Values |
|---|---|
| Decision | Pass, Redacted, Blocked |
| Severity | Info, Warning, Block |
| OutputStage | Bounds, PromptLeak, Exfiltration, PiiSecrets, Policy, Json, License |
| FindingAction | None, Stripped, Redacted, Blocked |
| StripOrBlock | Strip, Block |
| NormalizeOrBlock | Normalize, Block |
| StripOrBlockOrOff | Strip, Block, Off |
| RedactOrBlock | Redact, Block |
| SensitiveDataAction | Redact, Block, Off |
| StringLengthUnit | Utf16CodeUnits, TextElements |
| MaskStyle | Labeled, Formatted |
| PiiCategory | None, Ssn, CreditCard, Email, Phone, DateOfBirth, Default, All |
| AuditEventType | Unknown, Decision, Finding |
| AuditCallerIdMode | Hashed, Raw |
| AuditLogMode | Append, Create |
| LicenseStatus | Unlicensed, Trial, Licensed |

## Rule codes

The public constants are in `RuleCodes`. See the README for their descriptions and default severities. Rule codes are never reused or renumbered once released.

| Constant | Type | Value |
|---|---|---|
| MaxLengthExceeded | string | OUT001 |
| DisallowedControlCharacter | string | OUT002 |
| UnicodeNormalized | string | OUT003 |
| CanaryTokenLeak | string | OUT004 |
| SystemPromptLeak | string | OUT005 |
| ActiveContent | string | OUT006 |
| UnauthorizedLink | string | OUT007 |
| SuspiciousUrlPayload | string | OUT008 |
| PiiDetected | string | OUT009 |
| SecretDetected | string | OUT010 |
| PolicyViolation | string | OUT011 |
| PolicyCallbackFailed | string | OUT012 |
| JsonEnvelopeInvalid | string | OUT013 |
| JsonParseViolation | string | OUT014 |
| JsonSchemaViolation | string | OUT015 |
| RegexTimeout | string | OUT016 |
| LicenseInvalid | string | OUTL001 |

### OutputGuardLicenseException

| Property | Type | Default | Description |
|---|---|---|---|
| Code | string | OUTL001 | The exception's rule code. |

## Product information

| Member | Type | Description |
|---|---|---|
| DotNetFenceInfo.Product | string | The product name. |
| DotNetFenceInfo.Version | string | The product version. |
| DotNetFenceInfo.Company | string | The company that publishes the product. |
| DotNetFenceInfo.Copyright | string | The copyright statement. |
| DotNetFenceInfo.Runtime | string | The .NET runtime the application runs on. |
| DotNetFenceInfo.LicenseStatus | string | The license status as text. |
| DotNetFenceInfo.Description | string | One line that identifies the build. |
| DotNetFenceInfo.Report() | string | A text report for support. |
| DotNetFenceLicense.Status | LicenseStatus | The license status. Always `Licensed`. |
| DotNetFenceLicense.IsLicensed | bool | Always `true`. |
| DotNetFenceLicense.LicenseSummary | string? | Always `null`; the free component has no license key. |
| DotNetFenceLicense.TrialNotice | string? | Always `null`; the free component has no trial. |

## OutputGuardDefaults

| Constant | Type | Value |
|---|---|---|
| `MaxChars` | `int` | `100000` |
| `MaxBytes` | `int` | `400000` |
| `MaxJsonDepth` | `int` | `32` |
| `RegexTimeout` | `TimeSpan` | `250 milliseconds` |
| `PolicyTimeout` | `TimeSpan` | `2 seconds` |
