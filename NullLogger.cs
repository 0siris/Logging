using System.ComponentModel;
using System.Runtime.CompilerServices;
using Serilog.Core;
using Serilog.Events;

namespace LoggerLib
{
    /// <summary>
    /// No-op logger implementation for scenarios that explicitly require silent logging.
    /// </summary>
    public sealed class NullLogger : ILog {
        /// <summary>
        /// Shared no-op logger instance.
        /// </summary>
        public static readonly ILog Instance = new NullLogger();

        private NullLogger() { }

        /// <inheritdoc />
        public LogEventLevel MinimumLevel { get; set; } = LogEventLevel.Fatal;

        /// <inheritdoc />
        public void Trace(
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        public void VerboseTrace(
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Verbose(
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Verbose<T1>(
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Verbose<T1, T2>(
            [Localizable(false)] string message,
            T1 p1,
            T2 p2,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Verbose(
            Exception exception,
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Verbose<T1>(
            Exception exception,
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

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
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Debug(
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Debug<T1>(
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Debug<T1, T2>(
            [Localizable(false)] string message,
            T1 p1,
            T2 p2,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Debug(
            Exception exception,
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Debug<T1>(
            Exception exception,
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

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
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Info(
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Info<T1>(
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Info<T1, T2>(
            [Localizable(false)] string message,
            T1 p1,
            T2 p2,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Info(
            Exception exception,
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Info<T1>(
            Exception exception,
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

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
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Warn(
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Warn<T1>(
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Warn<T1, T2>(
            [Localizable(false)] string message,
            T1 p1,
            T2 p2,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Warn(
            Exception exception,
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Warn<T1>(
            Exception exception,
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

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
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Error(
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Error<T1>(
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Error<T1, T2>(
            [Localizable(false)] string message,
            T1 p1,
            T2 p2,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Error(
            Exception exception,
            [Localizable(false)] string message,
            object?[]? propertyValues = null,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

        /// <inheritdoc />
        [MessageTemplateFormatMethod("message")]
        public void Error<T1>(
            Exception exception,
            [Localizable(false)] string message,
            T1 p1,
            [CallerFilePath] string path = "?",
            [CallerLineNumber] int line = -1,
            [CallerMemberName] string method = "?"
        ) { }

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
        ) { }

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
        ) { }
    }
}
