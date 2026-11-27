using System.ComponentModel;
using System.Runtime.CompilerServices;
using Serilog.Core;
using Serilog.Events;

namespace LoggerLib;

/// <summary>
/// Static logging facade for quick access to the configured <see cref="ILog" /> implementation.
/// </summary>
public static class Logger {
    private static ILog current = ConsoleLogger.Instance;

    /// <summary>
    /// Gets the currently configured logger implementation.
    /// </summary>
    public static ILog Current => Volatile.Read(ref current);

    /// <summary>
    /// Gets or sets the minimum level used by the current logger implementation.
    /// </summary>
    public static LogEventLevel MinimumLevel {
        get => Current.MinimumLevel;
        set => Current.MinimumLevel = value;
    }

    /// <summary>
    /// Maps the static logger facade to a concrete logger instance, typically provided by DI.
    /// </summary>
    /// <param name="log">Logger instance to use for subsequent static calls.</param>
    public static void Use(ILog log) => Interlocked.Exchange(ref current, log ?? ConsoleLogger.Instance);

    /// Installs the host logger if no logger has been explicitly configured.
    public static void UseIfDefault(ILog log) {
        ArgumentNullException.ThrowIfNull(log);
        Interlocked.CompareExchange(ref current, log, ConsoleLogger.Instance);
    }

    /// <summary>
    /// Resets the static logger facade to the default console logger.
    /// </summary>
    public static void Reset() => Interlocked.Exchange(ref current, ConsoleLogger.Instance);

    /// <summary>
    /// Switches the current logger to a new minimum level at runtime.
    /// </summary>
    public static void SwitchMinimumLevel(LogEventLevel minimumLevel) => Current.MinimumLevel = minimumLevel;

    /// <summary>
    /// Writes a trace marker message using caller metadata only.
    /// Internally this is emitted as <c>Info("Trace")</c>.
    /// </summary>
    public static void Trace(
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Trace(path, line, method);

    /// <summary>
    /// Writes a verbose trace marker message using caller metadata only.
    /// Internally this is emitted as <c>Verbose("Trace")</c>.
    /// </summary>
    public static void VerboseTrace(
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.VerboseTrace(path, line, method);

    /// <summary>
    /// Writes a verbose-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Verbose(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Verbose(message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Verbose<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Verbose(message, p1, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Verbose<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Verbose(message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Verbose<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Verbose(message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Verbose(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Verbose(exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Verbose<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Verbose(exception, message, p1, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Verbose<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Verbose(exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a verbose-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Verbose<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Verbose(exception, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a debug-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Debug(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Debug(message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a debug-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Debug<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Debug(message, p1, path, line, method);

    /// <summary>
    /// Writes a debug-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Debug<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Debug(message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a debug-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Debug<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Debug(message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a debug-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Debug(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Debug(exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a debug-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Debug<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Debug(exception, message, p1, path, line, method);

    /// <summary>
    /// Writes a debug-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Debug<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Debug(exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a debug-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Debug<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Debug(exception, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes an information-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Info(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Info(message, propertyValues, path, line, method);

    /// <summary>
    /// Writes an information-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Info<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Info(message, p1, path, line, method);

    /// <summary>
    /// Writes an information-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Info<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Info(message, p1, p2, path, line, method);

    /// <summary>
    /// Writes an information-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Info<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Info(message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes an information-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Info(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Info(exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes an information-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Info<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Info(exception, message, p1, path, line, method);

    /// <summary>
    /// Writes an information-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Info<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Info(exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes an information-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Info<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Info(exception, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a warning-level message when a message template is supplied.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Warn(
        [Localizable(false)] string? message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) {
        if (message is not null)
            Current.Warn(message, propertyValues, path, line, method);
    }

    /// <summary>
    /// Writes a warning-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Warn<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Warn(message, p1, path, line, method);

    /// <summary>
    /// Writes a warning-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Warn<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Warn(message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a warning-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Warn<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Warn(message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes a warning-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Warn(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Warn(exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes a warning-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Warn<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Warn(exception, message, p1, path, line, method);

    /// <summary>
    /// Writes a warning-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Warn<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Warn(exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes a warning-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Warn<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Warn(exception, message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes an error-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Error(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Error(message, propertyValues, path, line, method);

    /// <summary>
    /// Writes an error-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Error<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Error(message, p1, path, line, method);

    /// <summary>
    /// Writes an error-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Error<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Error(message, p1, p2, path, line, method);

    /// <summary>
    /// Writes an error-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Error<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Error(message, p1, p2, p3, path, line, method);

    /// <summary>
    /// Writes an error-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Error(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Error(exception, message, propertyValues, path, line, method);

    /// <summary>
    /// Writes an error-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Error<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Error(exception, message, p1, path, line, method);

    /// <summary>
    /// Writes an error-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Error<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Error(exception, message, p1, p2, path, line, method);

    /// <summary>
    /// Writes an error-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    public static void Error<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    ) =>
        Current.Error(exception, message, p1, p2, p3, path, line, method);
}
