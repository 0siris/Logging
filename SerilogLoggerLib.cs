using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Elastic.Ingest.Elasticsearch;
using Elastic.Ingest.Elasticsearch.DataStreams;
using Elastic.Serilog.Sinks;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using CoreLogger = Serilog.Core.Logger;

namespace LoggerLib;

/// <summary>
/// Standard Serilog-backed implementation of <see cref="ILog" />.
/// </summary>
public sealed class SerilogLoggerLib : ILog, IDisposable {
    /// <summary>
    /// Default output template including caller metadata.
    /// </summary>
    private const string Template =
        "{FilePath}({LineNumber}): {Timestamp:dd.MM.yy HH:mm:ss} [{Level:u3}] in {MemberName} ‒ {Message:lj} {NewLine}{Exception}";

    private const string ElasticsearchUrlEnvironmentVariable = "DOCSHARP_ELASTICSEARCH_URL";
    private static readonly Uri DefaultElasticsearchEndpoint = new("http://localhost:9200", UriKind.Absolute);
    private static readonly TimeSpan ElasticsearchProbeTimeout = TimeSpan.FromMilliseconds(1000);

    private readonly ILogger? logger;
    private readonly Func<ILogger>? getLogger;
    private readonly CoreLogger? disposableLogger;
    private readonly LoggingLevelSwitch minimumLevelSwitch;

    /// <summary>
    /// Creates a standard logger that writes to console, debug output, and rolling files,
    /// plus Elasticsearch when an endpoint probe succeeds.
    /// </summary>
    /// <param name="rollingFilePath">Rolling file path pattern, for example <c>logs/docsharp-.log</c>.</param>
    public SerilogLoggerLib(string rollingFilePath = "logs/docsharp-.log") {
        minimumLevelSwitch = new LoggingLevelSwitch(LogEventLevel.Information);
        disposableLogger = CreateDefaultLogger(rollingFilePath, minimumLevelSwitch);
        logger = disposableLogger;
    }

    /// <summary>
    /// Creates a logger wrapper around an externally provided Serilog logger.
    /// </summary>
    /// <param name="logger">External Serilog logger instance.</param>
    public SerilogLoggerLib(ILogger logger) {
        minimumLevelSwitch = new LoggingLevelSwitch(LogEventLevel.Information);
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>Uses the host's current Serilog logger and log level switch.</summary>
    /// <param name="getLogger">Resolves the logger for each enabled call.</param>
    /// <param name="minimumLevelSwitch">The host's shared minimum level switch.</param>
    public SerilogLoggerLib(Func<ILogger> getLogger, LoggingLevelSwitch minimumLevelSwitch) {
        ArgumentNullException.ThrowIfNull(getLogger);
        ArgumentNullException.ThrowIfNull(minimumLevelSwitch);
        this.getLogger = getLogger;
        this.minimumLevelSwitch = minimumLevelSwitch;
    }

    /// <inheritdoc />
    public LogEventLevel MinimumLevel {
        get => minimumLevelSwitch.MinimumLevel;
        set => minimumLevelSwitch.MinimumLevel = value;
    }

    /// <inheritdoc />
    public void Trace(
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Info("Trace", path: path, line: line, method: method);

    /// <inheritdoc />
    public void VerboseTrace(
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Verbose("Trace", path: path, line: line, method: method);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Verbose(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Verbose, path, line, method)?.Verbose(message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Verbose<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Verbose, path, line, method)?.Verbose(message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Verbose<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Verbose, path, line, method)?.Verbose(message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Verbose<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Verbose, path, line, method)?.Verbose(message, p1, p2, p3);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Verbose(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Verbose, path, line, method)?.Verbose(exception, message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Verbose<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Verbose, path, line, method)?.Verbose(exception, message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Verbose<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Verbose, path, line, method)?.Verbose(exception, message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Verbose<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Verbose, path, line, method)?.Verbose(exception, message, p1, p2, p3);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Debug(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Debug, path, line, method)?.Debug(message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Debug<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Debug, path, line, method)?.Debug(message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Debug<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Debug, path, line, method)?.Debug(message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Debug<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Debug, path, line, method)?.Debug(message, p1, p2, p3);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Debug(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Debug, path, line, method)?.Debug(exception, message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Debug<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Debug, path, line, method)?.Debug(exception, message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Debug<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Debug, path, line, method)?.Debug(exception, message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Debug<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Debug, path, line, method)?.Debug(exception, message, p1, p2, p3);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    [DebuggerStepThrough]
    public void Info(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Information, path, line, method)?.Information(message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Info<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Information, path, line, method)?.Information(message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Info<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Information, path, line, method)?.Information(message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Info<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Information, path, line, method)?.Information(message, p1, p2, p3);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Info(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Information, path, line, method)?.Information(exception, message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Info<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Information, path, line, method)?.Information(exception, message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Info<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Information, path, line, method)?.Information(exception, message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Info<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Information, path, line, method)?.Information(exception, message, p1, p2, p3);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Warn(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Warning, path, line, method)?.Warning(message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Warn<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Warning, path, line, method)?.Warning(message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Warn<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Warning, path, line, method)?.Warning(message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Warn<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Warning, path, line, method)?.Warning(message, p1, p2, p3);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Warn(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Warning, path, line, method)?.Warning(exception, message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Warn<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Warning, path, line, method)?.Warning(exception, message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Warn<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Warning, path, line, method)?.Warning(exception, message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Warn<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Warning, path, line, method)?.Warning(exception, message, p1, p2, p3);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Error(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Error, path, line, method)?.Error(message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Error<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Error, path, line, method)?.Error(message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Error<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Error, path, line, method)?.Error(message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Error<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Error, path, line, method)?.Error(message, p1, p2, p3);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Error(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Error, path, line, method)?.Error(exception, message, propertyValues ?? []);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Error<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Error, path, line, method)?.Error(exception, message, p1);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Error<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Error, path, line, method)?.Error(exception, message, p1, p2);

    /// <inheritdoc />
    [MessageTemplateFormatMethod("message")]
    public void Error<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WithCaller(LogEventLevel.Error, path, line, method)?.Error(exception, message, p1, p2, p3);

    /// <summary>
    /// Disposes internally created Serilog logger resources.
    /// </summary>
    public void Dispose() => disposableLogger?.Dispose();

    /// <summary>
    /// Adds caller metadata to the log context.
    /// </summary>
    private ILogger? WithCaller(LogEventLevel level, string path, int line, string method) {
        if (level < minimumLevelSwitch.MinimumLevel)
            return null;

        var currentLogger = getLogger is null ? logger! : getLogger();
        if (!currentLogger.IsEnabled(level))
            return null;

        return currentLogger.ForContext("FilePath", path)
                            .ForContext("LineNumber", line)
                            .ForContext("MemberName", method)
                            .ForContext("ThreadId", Thread.CurrentThread.ManagedThreadId)
                            .ForContext("TaskId", Task.CurrentId);
    }

    /// <summary>
    /// Builds the default Serilog pipeline used by this assembly.
    /// Elasticsearch is added opportunistically when available.
    /// </summary>
    private static CoreLogger CreateDefaultLogger(string rollingFilePath, LoggingLevelSwitch minimumLevelSwitch) {
        EnsureLogDirectoryExists(rollingFilePath);

        var configuration = new LoggerConfiguration()
                            .MinimumLevel.ControlledBy(minimumLevelSwitch)
                            .WriteTo.Console(outputTemplate: Template)
                            .WriteTo.Debug(outputTemplate: Template)
                            .WriteTo.File(path: rollingFilePath,
                                          outputTemplate: Template,
                                          rollingInterval: RollingInterval.Day,
                                          retainedFileCountLimit: 14,
                                          shared: true);

        var elasticsearchEndpoint = ResolveElasticsearchEndpoint();
        if (IsElasticsearchEndpointAvailable(elasticsearchEndpoint)) {
            configuration = configuration.WriteTo.Elasticsearch([elasticsearchEndpoint],
                                                                options => {
                                                                    options.DataStream =
                                                                        new DataStreamName(
                                                                            "logs",
                                                                            "docsharp",
                                                                            "default");
                                                                    options.BootstrapMethod = BootstrapMethod.Silent;
                                                                });
        }

        return configuration.CreateLogger();
    }


    private static void EnsureLogDirectoryExists(string rollingFilePath) {
        var directory = Path.GetDirectoryName(rollingFilePath);
        if (string.IsNullOrWhiteSpace(directory))
            return;

        Directory.CreateDirectory(directory);
    }

    private static Uri ResolveElasticsearchEndpoint() {
        var configured = Environment.GetEnvironmentVariable(ElasticsearchUrlEnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(configured) &&
            Uri.TryCreate(configured.Trim(), UriKind.Absolute, out var parsed) &&
            (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps))
            return parsed;

        return DefaultElasticsearchEndpoint;
    }

    private static bool IsElasticsearchEndpointAvailable(Uri endpoint) {
        try {
            using var client = new HttpClient {
                Timeout = ElasticsearchProbeTimeout
            };
            using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            using var response = client.Send(request);
            return response.IsSuccessStatusCode;
        } catch {
            return false;
        }
    }
}

