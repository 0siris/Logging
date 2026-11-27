using System.ComponentModel;
using System.Runtime.CompilerServices;
using Serilog.Core;
using Serilog.Events;

namespace LoggerLib;

/// <summary>
/// Common logging abstraction used across DocSharp components.
/// </summary>
public interface ILog {
    /// <summary>
    /// Gets or sets the minimum level that is written by this logger instance.
    /// </summary>
    LogEventLevel MinimumLevel { get; set; }

    /// <summary>
    /// Writes a trace marker message using caller metadata only.
    /// Internally this is emitted as <c>Info("Trace")</c>.
    /// </summary>
    void Trace(
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a verbose trace marker message using caller metadata only.
    /// Internally this is emitted as <c>Verbose("Trace")</c>.
    /// </summary>
    void VerboseTrace(
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a verbose-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Verbose(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a verbose-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Verbose<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a verbose-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Verbose<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a verbose-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Verbose<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a verbose-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Verbose(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a verbose-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Verbose<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a verbose-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Verbose<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a verbose-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Verbose<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a debug-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Debug(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a debug-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Debug<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a debug-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Debug<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a debug-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Debug<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a debug-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Debug(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a debug-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Debug<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a debug-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Debug<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a debug-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Debug<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an information-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Info(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an information-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Info<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an information-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Info<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an information-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Info<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an information-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Info(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an information-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Info<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an information-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Info<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an information-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Info<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a warning-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Warn(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a warning-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Warn<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a warning-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Warn<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a warning-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Warn<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a warning-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Warn(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a warning-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Warn<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a warning-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Warn<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes a warning-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Warn<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an error-level message.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Error(
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an error-level message with one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Error<T1>(
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an error-level message with two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Error<T1, T2>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an error-level message with three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Error<T1, T2, T3>(
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an error-level message with an exception.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Error(
        Exception exception,
        [Localizable(false)] string message,
        object?[]? propertyValues = null,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an error-level message with an exception and one template property.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Error<T1>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an error-level message with an exception and two template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Error<T1, T2>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );

    /// <summary>
    /// Writes an error-level message with an exception and three template properties.
    /// </summary>
    [MessageTemplateFormatMethod("message")]
    void Error<T1, T2, T3>(
        Exception exception,
        [Localizable(false)] string message,
        T1 p1,
        T2 p2,
        T3 p3,
        [CallerFilePath] string path = "?",
        [CallerLineNumber] int line = -1,
        [CallerMemberName] string method = "?"
    );
}
