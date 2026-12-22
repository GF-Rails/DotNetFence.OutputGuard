# DotNetFence OutputGuard

DotNetFenceComponents Copyright (c) 2026 All rights reserved.

Non-streaming.

OutputGuard is a free component. No license key, trial or activation is needed. See also DotNetFence RagGuard, Guardrails and AgentShield at DotNetFenceComponents.com.

Targets: .NET 8 and .NET 10. Namespace: `DotNetFence.OutputGuard`. The DI extension remains in `DotNetFence.OutputGuard.DependencyInjection` and is included in `DotNetFence.OutputGuard.dll`.

## Quick start

```csharp
var guard = new OutputGuard();
OutputEvaluationResult r = guard.Evaluate(modelAnswer);
if (r.IsAllowed) Show(r.SanitizedText!);   // SanitizedText is null when blocked
```

JSON to a typed object:

```csharp
r = guard.Evaluate<Ticket>(modelAnswer);
if (r.IsAllowed) Use(r.Value!);            // Value is null when blocked
```

Dependency injection:

```csharp
services.AddOutputGuard(o => o.AllowedHosts.Add("docs.example.com"));
```

The `AddOutputGuard` helpers are part of `DotNetFence.OutputGuard.dll`; there is no separate DI DLL. NuGet restores the required `Microsoft.Extensions.DependencyInjection.Abstractions` dependency. The Microsoft assembly is not bundled with OutputGuard.

For direct-DLL users, if the host does not already provide the abstractions assembly, add the package version matching the target framework:

| Target framework | Package | Version |
|---|---|---|
| .NET 8 | `Microsoft.Extensions.DependencyInjection.Abstractions` | 8.0.2 |
| .NET 10 | `Microsoft.Extensions.DependencyInjection.Abstractions` | 10.0.12 |

Install the matching package with `dotnet add package Microsoft.Extensions.DependencyInjection.Abstractions --version 8.0.2` for .NET 8 or `dotnet add package Microsoft.Extensions.DependencyInjection.Abstractions --version 10.0.12` for .NET 10.

When upgrading from a release with a separate DI DLL, rebuild against the new release and remove any manual reference to `DotNetFence.OutputGuard.DependencyInjection.dll`. The `using DotNetFence.OutputGuard.DependencyInjection;` statement remains valid.

Blocked content returns `Decision.Blocked`. Null arguments and invalid options can throw exceptions; asynchronous cancellation throws `OperationCanceledException`. One instance is safe for concurrent use.

## Options are fixed at construction

OutputGuard copies its options when you create it, and validates them at that point. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new OutputGuard from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

## Pipeline

1. Bounds and Unicode normalization.
2. Canary token and system prompt leak.
3. Active content, links and URL payloads.
4. Personal data and secrets.
5. Your optional policy.
6. Audit.

A block stops the pipeline after the current stage. Timeouts and internal errors fail closed (OUT016 or OUT012).

## Rule codes

| Code | Name | Default severity |
|---|---|---|
| OUT001 | MaxLengthExceeded | Block |
| OUT002 | DisallowedControlCharacter | Warning (stripped) |
| OUT003 | UnicodeNormalized | Warning (normalized) |
| OUT004 | CanaryTokenLeak | Block |
| OUT005 | SystemPromptLeak | Block |
| OUT006 | ActiveContent | Warning (stripped) |
| OUT007 | UnauthorizedLink | Warning (stripped) |
| OUT008 | SuspiciousUrlPayload | Warning (stripped) |
| OUT009 | PiiDetected | Warning (redacted) |
| OUT010 | SecretDetected | Block |
| OUT011 | PolicyViolation | Block |
| OUT012 | PolicyCallbackFailed | Block |
| OUT013 | JsonEnvelopeInvalid | Block |
| OUT014 | JsonParseViolation | Block |
| OUT015 | JsonSchemaViolation | Block |
| OUT016 | RegexTimeout (fails closed) | Block |

Rule codes are never reused or renumbered once released.

## Defaults

| Setting | Default |
|---|---|
| Maximum characters / bytes | 100,000 / 400,000 |
| Control characters | Strip |
| Unicode normalization | Normalize (NFKC) |
| Links | Strip unless the host is allowed |
| Active content | Strip |
| Active HTML (scripts, frames, handlers) | Stripped |
| Mail links | Allowed |
| Social security numbers, credit cards | Redact |
| Email, phone, date of birth | Off |
| Secrets | Block |
| Bearer tokens | Redact |
| Maximum JSON depth | 32 |
| Unknown JSON properties | Allowed |
| Regex timeout | 250 ms |
| Policy timeout | 2 s |

## Masking options

`MaskStyle` chooses how redacted values look: `Labeled` (the default) or `Formatted`. Set `SsnShowLastFour` to keep the last four digits of a formatted social security number, set `MaskText` for one replacement, or set `MaskFactory` to supply a mask by category tag. `MaskFactory` takes priority over an explicitly selected `MaskStyle`, which takes priority over `MaskText`.

## Privacy of results

Guard-generated findings and audit events do not carry the matched text. Findings can include a rule code, offsets, a JSON Pointer, a masked preview and a SHA-256 hash. Finding audit events include the rule code, offsets, JSON Pointer and hash where applicable, but not the masked preview.

See [docs/API.md](docs/API.md) and [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Users and the tamper-evident audit log

OutputGuard does not store or register users. Pass a `ClaimsPrincipal` directly (for example `HttpContext.User` in ASP.NET Core):

```csharp
using DotNetFence.OutputGuard;

var result = guard.Evaluate(text, HttpContext.User);
```

The same works with `EvaluateAsync`, `Evaluate<T>`, `EvaluateAsync<T>`, `EvaluateJson<T>` and `EvaluateJsonAsync<T>`, including the JSON type-info variants. For a correlation id or other request details, use an `OutputContext` instead:

```csharp
var context = OutputContext.FromPrincipal(HttpContext.User, correlationId);
var result = guard.Evaluate(text, context);
```

The user id comes from the name identifier claim (or the name). An anonymous principal gives no user id, and the caller is written as `anonymous`. Audit events carry a lowercase hexadecimal hash of the user id by default, never the id itself. Set `AuditCallerIdKey` on `OutputGuardOptions` to use a keyed hash (HMAC-SHA256) that cannot be matched without the key, or set `AuditCallerIdMode` to `Raw` to write the id as it is. Every event carries the component name `OutputGuard`.

`AuditLog` is an optional `IAuditLog` that writes every event to a file. With `tamperEvident: true` it writes a hash chain, optionally encrypted with a 32-byte key that you supply:

```csharp
var log = new AuditLog("audit.log", AuditLogMode.Create, tamperEvident: true);
var options = new OutputGuardOptions { AuditLog = log };
var guard = new OutputGuard(options);
var result = guard.Evaluate("A clean answer.");
bool intact = log.Verify();
```

The chain reduces risk but is not immutable or tamper-proof. `Verify` checks the remaining chain; it cannot detect removal of the final entries without an independently stored checkpoint, and a person able to rewrite an unencrypted log can recompute its unkeyed hashes. Guard-generated events do not carry the response text or matched values.

You can also read the log back with `AuditLog` itself: `Read()` returns every entry, `Read(type)` the entries of one type, `Find("text")` the entries that mention a text, `Get(number)` one entry, `First(count)` and `Last(count)` the oldest and newest entries, and `Count()` the number of entries. `Write("note")` adds a note of your own. `AuditLogMode.Append` continues an existing file and `AuditLogMode.Create` starts a new one.

Release version: 1.2.0
