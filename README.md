# LoggerLib Design Notes

Updated: 2026-03-07

Dependency alignment (2026-11-06): the existing Serilog reference is pinned to 4.4.0, matching the
MeshMeister logging owner. Public logging signatures, sink configuration and caller metadata are unchanged.

## Purpose

This document captures the logging API design decisions for `LoggerLib`.

`LoggerLib` and `LoggerLib.Tests` target .NET 11. Use the .NET 11 SDK to build and test this repository.

## Core Abstractions

- `ILog`: central logging abstraction used across projects.
- `Logger`: static facade that maps to the DI-provided `ILog` instance.
- `SerilogLoggerLib`: Serilog implementation (Console, Debug, rolling file, optional Elasticsearch if reachable).
- `ConsoleLogger`: default fallback implementation when no other logger is provided.
- `NullLogger`: explicit no-op logger.

A host can supply a function that resolves its active Serilog logger and a shared `LoggingLevelSwitch`.
Use `Logger.UseIfDefault` to install this integration when the console fallback is active and preserve
an explicitly configured `ILog`.

## API Design Decisions

- Add `Trace()` helper with caller-only signature (`path`, `line`, `method`).
    - Internally forwarded to `Info("Trace")`.
- Add `VerboseTrace()` helper with caller-only signature (`path`, `line`, `method`).
    - Internally forwarded to `Verbose("Trace")`.
- Add runtime loglevel switch via `MinimumLevel` (and `Logger.SwitchMinimumLevel(...)` facade helper).
- Keep existing array-based signatures for compatibility:
    - `object[]? propertyValues`
- Add typed overloads following Serilog-style patterns:
    - `<T1>`
    - `<T1, T2>`
    - `<T1, T2, T3>`
- Add exception-aware overloads using the same typed pattern.
- Keep caller metadata on all overloads:
    - `[CallerFilePath]`
    - `[CallerLineNumber]`
    - `[CallerMemberName]`
- Keep IDE support annotations on all message-template methods:
    - `[MessageTemplateFormatMethod("message")]`
    - `[Localizable(false)]` on `message`

## Overload Strategy

Target method families for each level (`Verbose`, `Debug`, `Info`, `Warn`, `Error`):

- `Level(string message, object[]? propertyValues = null, ...)`
- `Level<T1>(string message, T1 p1, ...)`
- `Level<T1, T2>(string message, T1 p1, T2 p2, ...)`
- `Level<T1, T2, T3>(string message, T1 p1, T2 p2, T3 p3, ...)`
- `Level(Exception exception, string message, object[]? propertyValues = null, ...)`
- `Level<T1>(Exception exception, string message, T1 p1, ...)`
- `Level<T1, T2>(Exception exception, string message, T1 p1, T2 p2, ...)`
- `Level<T1, T2, T3>(Exception exception, string message, T1 p1, T2 p2, T3 p3, ...)`

## Migration Rule For Existing Calls

- Existing calls with `<= 3` template parameters should be migrated to typed overloads.
- Calls with `> 3` template parameters should keep using array-based fallback overloads.
- This keeps call sites clearer while preserving full compatibility.

## Usage Examples

```csharp
log.Trace();
log.VerboseTrace();
Logger.MinimumLevel = Serilog.Events.LogEventLevel.Information;
Logger.SwitchMinimumLevel(Serilog.Events.LogEventLevel.Warning);
log.Info("Observed {Count} item(s).", count);
log.Warn("Path {Path} is not reachable on {Host}.", path, host);
log.Debug("Moved {Source} to {Target} in {DurationMs} ms.", source, target, durationMs);

log.Error(ex, "Failed to process {Path}.", path);
log.Warn(ex, "Retry {Retry} for {Operation} on {Path}.", retry, operation, path);
```

## Notes

- This is a design and usage reference for LoggerLib API shape.
- Keep this document aligned with `ILog`, `Logger`, and `SerilogLoggerLib` when signatures evolve.
