using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Channels;
using Serilog.Core;
using Serilog.Events;

namespace LoggerLib;

/// <summary>
/// Console-only <see cref="ILog" /> implementation with level-based color output.
/// </summary>
public sealed class ConsoleLogger : ILog, IDisposable {
    /// <summary>
    /// Shared console logger instance used as default fallback logger.
    /// </summary>
    public static readonly ILog Instance = new ConsoleLogger();

    private const int DefaultQueueCapacity = 1024;
    private const int DefaultEnqueueRetryDelayMs = 5;
    private const int DefaultMaxEnqueueWaitMs = 20;
    private const int DefaultShutdownFlushTimeoutMs = 2000;

    private readonly Channel<LogEntry> queue;
    private readonly Task writerTask;
    private readonly int enqueueRetryDelayMs;
    private readonly int maxEnqueueWaitMs;
    private readonly int shutdownFlushTimeoutMs;

    private long droppedEntries;
    private int disposeState;
    private int minimumLevel = (int)LogLevel.Verbose;

    private enum LogLevel {
        Verbose,
        Debug,
        Info,
        Warn,
        Error
    }

    private readonly struct LogEntry {
        public LogEntry(LogLevel level, string line, string? exceptionText) {
            Level = level;
            Line = line;
            ExceptionText = exceptionText;
        }

        public LogLevel Level { get; }
        public string Line { get; }
        public string? ExceptionText { get; }
    }

    /// <summary>
    /// Creates a console logger with an asynchronous bounded queue.
    /// </summary>
    public ConsoleLogger(
        int queueCapacity = DefaultQueueCapacity,
        int enqueueRetryDelayMs = DefaultEnqueueRetryDelayMs,
        int maxEnqueueWaitMs = DefaultMaxEnqueueWaitMs,
        int shutdownFlushTimeoutMs = DefaultShutdownFlushTimeoutMs
    ) {
        if (queueCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(queueCapacity));
        if (enqueueRetryDelayMs <= 0)
            throw new ArgumentOutOfRangeException(nameof(enqueueRetryDelayMs));
        if (maxEnqueueWaitMs < 0)
            throw new ArgumentOutOfRangeException(nameof(maxEnqueueWaitMs));
        if (shutdownFlushTimeoutMs <= 0)
            throw new ArgumentOutOfRangeException(nameof(shutdownFlushTimeoutMs));

        this.enqueueRetryDelayMs = enqueueRetryDelayMs;
        this.maxEnqueueWaitMs = maxEnqueueWaitMs;
        this.shutdownFlushTimeoutMs = shutdownFlushTimeoutMs;

        queue = Channel.CreateBounded<LogEntry>(new BoundedChannelOptions(queueCapacity) {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.Wait,
            AllowSynchronousContinuations = false
        });

        writerTask = Task.Factory.StartNew(static state => ((ConsoleLogger)state!).WriterLoopAsync(),
                                           this,
                                           CancellationToken.None,
                                           TaskCreationOptions.LongRunning,
                                           TaskScheduler.Default).Unwrap();
    }

    /// <inheritdoc />
    public LogEventLevel MinimumLevel {
        get => ToSerilogLevel((LogLevel)Volatile.Read(ref minimumLevel));
        set => Volatile.Write(ref minimumLevel, (int)ToInternalLevel(value));
    }

    /// <summary>
    /// Writes a trace marker message using caller metadata only.
    /// Internally this is emitted as <c>Info("Trace")</c>.
    /// </summary>
    public void Trace(
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Info, null, "Trace", (object[]?)null, path, line, method);

    /// <summary>
    /// Writes a verbose trace marker message using caller metadata only.
    /// Internally this is emitted as <c>Verbose("Trace")</c>.
    /// </summary>
    public void VerboseTrace(
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Verbose, null, "Trace", (object[]?)null, path, line, method);

    /// <summary>
    /// Writes a verbose-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Verbose(
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Verbose, null, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Verbose<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Verbose, null, message, p1, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Verbose<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Verbose, null, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Verbose, null, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Verbose(
        Exception exception,
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Verbose, exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Verbose<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Verbose, exception, message, p1, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with an exception and two template properties.
    /// </summary>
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
        WriteCore(LogLevel.Verbose, exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with an exception and three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Verbose, exception, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a debug-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Debug(
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Debug, null, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a debug-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Debug<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Debug, null, message, p1, path, line, method);

    /// <summary>
    /// Writes a debug-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Debug<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Debug, null, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a debug-level message with three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Debug, null, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a debug-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Debug(
        Exception exception,
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Debug, exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a debug-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Debug<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Debug, exception, message, p1, path, line, method);

    /// <summary>
    /// Writes a debug-level message with an exception and two template properties.
    /// </summary>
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
        WriteCore(LogLevel.Debug, exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a debug-level message with an exception and three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Debug, exception, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes an information-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Info(
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Info, null, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes an information-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Info<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Info, null, message, p1, path, line, method);

    /// <summary>
    /// Writes an information-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Info<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Info, null, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes an information-level message with three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Info, null, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes an information-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Info(
        Exception exception,
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Info, exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes an information-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Info<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Info, exception, message, p1, path, line, method);

    /// <summary>
    /// Writes an information-level message with an exception and two template properties.
    /// </summary>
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
        WriteCore(LogLevel.Info, exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes an information-level message with an exception and three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Info, exception, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a warning-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Warn(
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Warn, null, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a warning-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Warn<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Warn, null, message, p1, path, line, method);

    /// <summary>
    /// Writes a warning-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Warn<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Warn, null, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a warning-level message with three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Warn, null, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a warning-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Warn(
        Exception exception,
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Warn, exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a warning-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Warn<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Warn, exception, message, p1, path, line, method);

    /// <summary>
    /// Writes a warning-level message with an exception and two template properties.
    /// </summary>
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
        WriteCore(LogLevel.Warn, exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a warning-level message with an exception and three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Warn, exception, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes an error-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Error(
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Error, null, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes an error-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Error<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Error, null, message, p1, path, line, method);

    /// <summary>
    /// Writes an error-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Error<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Error, null, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes an error-level message with three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Error, null, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes an error-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Error(
        Exception exception,
        [Localizable(false)] string message,
        object[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Error, exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes an error-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public void Error<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        WriteCore(LogLevel.Error, exception, message, p1, path, line, method);

    /// <summary>
    /// Writes an error-level message with an exception and two template properties.
    /// </summary>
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
        WriteCore(LogLevel.Error, exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes an error-level message with an exception and three template properties.
    /// </summary>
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
        WriteCore(LogLevel.Error, exception, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Completes the internal queue and flushes pending entries best-effort.
    /// </summary>
    public void Dispose() {
        if (Interlocked.Exchange(ref disposeState, 1) != 0)
            return;

        queue.Writer.TryComplete();

        try {
            writerTask.Wait(shutdownFlushTimeoutMs);
        } catch (AggregateException) {
            // Swallow to keep logger shutdown best-effort.
        }

        GC.SuppressFinalize(this);
    }

    private void WriteCore(
        LogLevel level,
        Exception? exception,
        string message,
        object[]? propertyValues,
        string path,
        int line,
        string method
    ) {
        if (!IsEnabled(level))
            return;

        var span = propertyValues is null
            ? ReadOnlySpan<object?>.Empty
            : propertyValues.AsSpan();

        WriteCore(level, exception, message, span, path, line, method);
    }

    private void WriteCore<T1>(
        LogLevel level,
        Exception? exception,
        string message,
        T1 p1,
        string path,
        int line,
        string method
    ) {
        if (!IsEnabled(level))
            return;

        var renderedMessage = RenderMessage(message, p1);
        WriteRendered(level, exception, renderedMessage, path, line, method);
    }

    private void WriteCore<T1, T2>(
        LogLevel level,
        Exception? exception,
        string message,
        T1 p1,
        T2 p2,
        string path,
        int line,
        string method
    ) {
        if (!IsEnabled(level))
            return;

        var renderedMessage = RenderMessage(message, p1, p2);
        WriteRendered(level, exception, renderedMessage, path, line, method);
    }

    private void WriteCore<T1, T2, T3>(
        LogLevel level,
        Exception? exception,
        string message,
        T1 p1,
        T2 p2,
        T3 p3,
        string path,
        int line,
        string method
    ) {
        if (!IsEnabled(level))
            return;

        var renderedMessage = RenderMessage(message, p1, p2, p3);
        WriteRendered(level, exception, renderedMessage, path, line, method);
    }

    private void WriteCore(
        LogLevel level,
        Exception? exception,
        string message,
        ReadOnlySpan<object?> propertyValues,
        string path,
        int line,
        string method
    ) {
        if (Volatile.Read(ref disposeState) != 0)
            return;
        if (!IsEnabled(level))
            return;

        var renderedMessage = propertyValues.IsEmpty
            ? message
            : RenderMessage(message, propertyValues);

        WriteRendered(level, exception, renderedMessage, path, line, method);
    }

    private void WriteRendered(
        LogLevel level,
        Exception? exception,
        string renderedMessage,
        string path,
        int line,
        string method
    ) {
        if (Volatile.Read(ref disposeState) != 0)
            return;

        var timestamp = DateTime.Now.ToString("dd.MM.yy HH:mm:ss", CultureInfo.InvariantCulture);
        var outputLine = $"{path}({line}): {timestamp} [{GetLevelToken(level)}] in {method} - {renderedMessage}";
        var exceptionText = exception?.ToString();

        Enqueue(level, outputLine, exceptionText);
    }

    private void Enqueue(LogLevel level, string outputLine, string? exceptionText) {
        if (Volatile.Read(ref disposeState) != 0)
            return;

        var entry = new LogEntry(level, outputLine, exceptionText);
        if (queue.Writer.TryWrite(entry))
            return;

        var waitedMilliseconds = 0;
        while (waitedMilliseconds < maxEnqueueWaitMs) {
            if (Volatile.Read(ref disposeState) != 0)
                return;

            var remaining = maxEnqueueWaitMs - waitedMilliseconds;
            var delay = remaining < enqueueRetryDelayMs ? remaining : enqueueRetryDelayMs;
            if (delay <= 0)
                break;

            Thread.Sleep(delay);
            waitedMilliseconds += delay;

            if (queue.Writer.TryWrite(entry))
                return;
        }

        Interlocked.Increment(ref droppedEntries);
    }

    private async Task WriterLoopAsync() {
        await foreach (var entry in queue.Reader.ReadAllAsync().ConfigureAwait(false)) {
            WriteDroppedSummaryIfNeeded();
            WriteEntry(entry);
        }

        WriteDroppedSummaryIfNeeded();
    }

    private void WriteDroppedSummaryIfNeeded() {
        var dropped = Interlocked.Exchange(ref droppedEntries, 0);
        if (dropped <= 0)
            return;

        var timestamp = DateTime.Now.ToString("dd.MM.yy HH:mm:ss", CultureInfo.InvariantCulture);
        var line = $"ConsoleLogger(-1): {timestamp} [WRN] in Queue - {dropped} log entries dropped.";
        WriteEntry(new LogEntry(LogLevel.Warn, line, null));
    }

    private static void WriteEntry(LogEntry entry) {
        var previousColor = Console.ForegroundColor;
        try {
            Console.ForegroundColor = GetColor(entry.Level);
            Console.WriteLine(entry.Line);
            if (!string.IsNullOrEmpty(entry.ExceptionText))
                Console.WriteLine(entry.ExceptionText);
        } finally {
            Console.ForegroundColor = previousColor;
        }
    }

    private static string RenderMessage<T1>(string message, T1 p1) =>
        RenderMessageFast(message, valueCount: 1, p1, null, null);

    private static string RenderMessage<T1, T2>(string message, T1 p1, T2 p2) =>
        RenderMessageFast(message, valueCount: 2, p1, p2, null);

    private static string RenderMessage<T1, T2, T3>(string message, T1 p1, T2 p2, T3 p3) =>
        RenderMessageFast(message, valueCount: 3, p1, p2, p3);

    internal static string RenderTemplateForTesting(string message, object[] propertyValues) =>
        RenderMessage(message, propertyValues.AsSpan());

    internal static string RenderTemplateForTesting<T1, T2>(string message, T1 p1, T2 p2) =>
        RenderMessage(message, p1, p2);

    private static string RenderMessageFast(
        string message,
        int valueCount,
        object? value0,
        object? value1,
        object? value2
    ) {
        var builder = new StringBuilder(message.Length + (valueCount * 8));
        var valueIndex = 0;
        var index = 0;

        while (index < message.Length) {
            var current = message[index];
            if (current == '{') {
                if (index + 1 < message.Length && message[index + 1] == '{') {
                    builder.Append('{');
                    index += 2;
                    continue;
                }

                var closingBraceIndex = message.IndexOf('}', index + 1);
                if (closingBraceIndex > index + 1) {
                    if (valueIndex < valueCount) {
                        AppendFormattedValue(builder, GetFastValue(valueIndex, value0, value1, value2));
                        valueIndex++;
                    } else {
                        builder.Append(message, index, closingBraceIndex - index + 1);
                    }

                    index = closingBraceIndex + 1;
                    continue;
                }
            }

            if (current == '}' && index + 1 < message.Length && message[index + 1] == '}') {
                builder.Append('}');
                index += 2;
                continue;
            }

            builder.Append(current);
            index++;
        }

        if (valueIndex < valueCount) {
            builder.Append(" [");
            AppendFormattedValue(builder, GetFastValue(valueIndex, value0, value1, value2));
            valueIndex++;

            while (valueIndex < valueCount) {
                builder.Append(", ");
                AppendFormattedValue(builder, GetFastValue(valueIndex, value0, value1, value2));
                valueIndex++;
            }

            builder.Append(']');
        }

        return builder.ToString();
    }

    private static string RenderMessage(string message, ReadOnlySpan<object?> propertyValues) {
        var builder = new StringBuilder(message.Length + (propertyValues.Length * 8));
        var valueIndex = 0;
        var index = 0;

        while (index < message.Length) {
            var current = message[index];
            if (current == '{') {
                if (index + 1 < message.Length && message[index + 1] == '{') {
                    builder.Append('{');
                    index += 2;
                    continue;
                }

                var closingBraceIndex = message.IndexOf('}', index + 1);
                if (closingBraceIndex > index + 1) {
                    if (valueIndex < propertyValues.Length) {
                        AppendFormattedValue(builder, propertyValues[valueIndex]);
                        valueIndex++;
                    } else {
                        builder.Append(message, index, closingBraceIndex - index + 1);
                    }

                    index = closingBraceIndex + 1;
                    continue;
                }
            }

            if (current == '}' && index + 1 < message.Length && message[index + 1] == '}') {
                builder.Append('}');
                index += 2;
                continue;
            }

            builder.Append(current);
            index++;
        }

        if (valueIndex < propertyValues.Length) {
            builder.Append(" [");
            AppendFormattedValue(builder, propertyValues[valueIndex]);
            valueIndex++;

            while (valueIndex < propertyValues.Length) {
                builder.Append(", ");
                AppendFormattedValue(builder, propertyValues[valueIndex]);
                valueIndex++;
            }

            builder.Append(']');
        }

        return builder.ToString();
    }

    private static object? GetFastValue(int index, object? value0, object? value1, object? value2) =>
        index switch {
            0 => value0,
            1 => value1,
            2 => value2,
            _ => null
        };

    private static void AppendFormattedValue(StringBuilder builder, object? value) {
        if (value is null) {
            builder.Append("null");
            return;
        }

        if (value is IFormattable formattable) {
            builder.Append(formattable.ToString(null, CultureInfo.InvariantCulture));
            return;
        }

        builder.Append(value);
    }

    private bool IsEnabled(LogLevel level) => level >= (LogLevel)Volatile.Read(ref minimumLevel);

    private static LogLevel ToInternalLevel(LogEventLevel level) =>
        level switch {
            LogEventLevel.Verbose => LogLevel.Verbose,
            LogEventLevel.Debug => LogLevel.Debug,
            LogEventLevel.Information => LogLevel.Info,
            LogEventLevel.Warning => LogLevel.Warn,
            LogEventLevel.Error => LogLevel.Error,
            LogEventLevel.Fatal => LogLevel.Error,
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Unsupported log level.")
        };

    private static LogEventLevel ToSerilogLevel(LogLevel level) =>
        level switch {
            LogLevel.Verbose => LogEventLevel.Verbose,
            LogLevel.Debug => LogEventLevel.Debug,
            LogLevel.Info => LogEventLevel.Information,
            LogLevel.Warn => LogEventLevel.Warning,
            LogLevel.Error => LogEventLevel.Error,
            _ => LogEventLevel.Information
        };

    private static string GetLevelToken(LogLevel level) =>
        level switch {
            LogLevel.Verbose => "VRB",
            LogLevel.Debug => "DBG",
            LogLevel.Info => "INF",
            LogLevel.Warn => "WRN",
            LogLevel.Error => "ERR",
            _ => "UNK"
        };

    private static ConsoleColor GetColor(LogLevel level) =>
        level switch {
            LogLevel.Verbose => ConsoleColor.DarkGray,
            LogLevel.Debug => ConsoleColor.Gray,
            LogLevel.Info => ConsoleColor.White,
            LogLevel.Warn => ConsoleColor.Yellow,
            LogLevel.Error => ConsoleColor.Red,
            _ => ConsoleColor.White
        };
}
