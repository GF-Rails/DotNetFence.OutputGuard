# DotNetFence OutputGuard Architecture

Copyright (c) 2026 DotNetFence. All rights reserved.

## Design

- OutputGuard is a deterministic, rule-based, in-process library for inspecting a raw model response before it is shown or parsed.
- Evaluation uses no model, database or network code. License activation is outside evaluation and this component is always licensed.
- Core types live in `DotNetFence.OutputGuard`; DI registration helpers retain the `DotNetFence.OutputGuard.DependencyInjection` namespace and are compiled into the core assembly.
- `OutputGuard` is independent of the RagGuard, Guardrails and AgentShield components.
- `OutputGuardOptions` are validated and copied into an internal guard copy at construction. Later changes to the source options object have no effect.
- `OutputGuard` is safe for concurrent evaluation and stores no per-request mutable state.
- Internal evaluation failures, regex timeouts and policy failures fail closed with `Decision.Blocked`. Caller cancellation can instead propagate `OperationCanceledException` from asynchronous evaluation.

## Projects

| Project | Responsibility |
|---|---|
| `DotNetFence.OutputGuard` | Core guard, stages, JSON handling, models, options, auditing, licensing and `AddOutputGuard` registrations. |
| `Tests` | Unit and integration coverage. |
| `Demo` | Console examples. |

## Text pipeline

| Stage | Work |
|---|---|
| 1 Bounds | Character and UTF-8 byte limits, disallowed control characters, invisible or invalid Unicode and NFKC normalization. |
| 2 Prompt leak | Canary tokens and copied system prompt n-grams. Prompt text is not retained after hashes are prepared. |
| 3 Exfiltration | Dangerous schemes and active content, links against the allowed-host list, relative and mailto rules, and suspicious URL payloads. |
| 4 Personal data and secrets | SSN and Luhn-valid card checks, optional email, phone and date-of-birth checks, and provider, bearer, JWT, connection-string and private-key formats. |
| 5 Policy | Optional synchronous or asynchronous application callback, evaluated against sanitized text with a timeout. |
| 6 Audit | One finding event per finding and one final decision event. Raw and matched text is not included. |

The active-content and link scanner and the personal-data and secrets scanner each rescan their own edits, within bounded passes. Later stages do not rerun earlier stages.

## JSON pipeline

JSON evaluation first applies bounds, then validates the optional code-fence envelope and strict JSON parse. Duplicate property names are rejected. Every object name and string value is recursively passed through the text stages, with JSON Pointers attached to findings. For a top-level object, `AddSchema<T>` rules are checked; attribute-based rules are also checked when no `JsonTypeInfo<T>` is supplied. An optional policy runs on the sanitized JSON, and deserialization occurs only when the final response is allowed.

Unknown properties can optionally be rejected using reflection or supplied `JsonTypeInfo<T>` metadata. The reflection path uses the options' `JsonSerializerOptions`; the supplied type-info path supports trimming and AOT scenarios. Use `AddSchema<T>` for schema rules with the type-info overloads, which do not inspect schema attributes.

## Policy execution

The synchronous policy runs on a pool thread and is bounded by `PolicyTimeout`. The asynchronous policy is linked to the caller's cancellation token and the policy timeout. Timeout, exception or null results block the response with `OUT012`. A replacement from `PolicyDecision.Redact` is applied after the earlier stages and is not rescanned by those stages.

## Results and privacy

`OutputEvaluationResult` contains the overall decision, sanitized text, findings, rule codes and elapsed time. JSON results additionally contain the deserialized value. Blocked responses have null sanitized text and `default(T)` for the value, which is not null for non-nullable value types.

Guard-generated findings and audit events do not carry matched text or the raw response. Findings can include rule codes, offsets, JSON Pointers, masked previews and SHA-256 hashes. Finding audit events include codes, offsets, JSON Pointers and hashes where applicable, but not masked previews. Audit decision events include the response length and response SHA-256.

## Auditing

The default sink is `NullAuditLog`. A custom `IAuditLog` receives finding and decision events. Its exceptions are reported through `AuditErrorHandler` and never change the evaluation decision.

`AuditLog` writes thread-safe JSON-lines entries. It can continue an existing append log, delete an existing file in create mode, chain hashes in tamper-evident mode and encrypt lines with a 32-byte AES-GCM key. Verification checks the remaining chain, but cannot detect removal of the final entries without an independently stored checkpoint. The unkeyed hash chain is not immutable or tamper-proof: someone able to rewrite an unencrypted log can recompute it.

## Users

OutputGuard has no user store. `OutputContext` carries caller details supplied by the application. `OutputContext.FromPrincipal` derives `UserId` from the name identifier or name claim. `DotNetFenceUser` creates a `ClaimsPrincipal` for applications whose own user identity is not already one of those types.

Audit caller IDs are hashed by default: HMAC-SHA256 with `AuditCallerIdKey` when a key is configured, or plain SHA-256 otherwise. Raw mode is optional.

## Dependency injection

`AddOutputGuard` is compiled into `DotNetFence.OutputGuard.dll` and registers a singleton `OutputGuard` and singleton `OutputGuardOptions`. A registered `IAuditLog` is copied into the default options. The optional configure action runs once when `OutputGuardOptions` is first resolved; changing configuration after the container is built does not change the existing guard's copied options. There are no hosted-service registrations. The main assembly depends on `Microsoft.Extensions.DependencyInjection.Abstractions` (8.0.2 for net8.0 and 10.0.12 for net10.0); these Microsoft assemblies are external and are never bundled. Direct-DLL hosts must supply the matching package if the host does not already provide it. Upgrading from a release with a separate DI DLL requires rebuilding and removing the manual reference to that DLL.

## Licensing

OutputGuard is a free component. `DotNetFenceLicense.Status` is always `Licensed`, activation and deactivation are no-ops, and evaluation has no license network call.

See [API.md](API.md) for public signatures and defaults.
