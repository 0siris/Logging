using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text;
using LoggerLib;
using Serilog.Events;
using Xunit;

namespace LoggerLib.Tests;

public sealed class ConsoleLoggerTests {
    [Fact]
    public void WritesMessagesInFifoOrder() {
        using var capture = new ConsoleCapture();
        using var logger = new ConsoleLogger(queueCapacity: 64,
                                             enqueueRetryDelayMs: 5,
                                             maxEnqueueWaitMs: 20,
                                             shutdownFlushTimeoutMs: 2000);

        logger.Info("First {Value}", 1);
        logger.Info("Second {Value}", 2);
        logger.Info("Third");

        logger.Dispose();

        var lines = capture.GetLines();
        var firstIndex = FindIndex(lines, "First 1");
        var secondIndex = FindIndex(lines, "Second 2");
        var thirdIndex = FindIndex(lines, "Third");

        Assert.True(firstIndex >= 0, "First message not found.");
        Assert.True(secondIndex > firstIndex, "Second message should appear after first.");
        Assert.True(thirdIndex > secondIndex, "Third message should appear after second.");
    }

    [Fact]
    public void UsesExpectedColorMappingPerLevel() {
        var loggerType = typeof(ConsoleLogger);
        var levelType = loggerType.GetNestedType("LogLevel", BindingFlags.NonPublic);
        var getColor = loggerType.GetMethod("GetColor", BindingFlags.NonPublic | BindingFlags.Static);

        Assert.NotNull(levelType);
        Assert.NotNull(getColor);

        Assert.Equal(ConsoleColor.DarkGray, InvokeColor(levelType!, getColor!, "Verbose"));
        Assert.Equal(ConsoleColor.Gray, InvokeColor(levelType!, getColor!, "Debug"));
        Assert.Equal(ConsoleColor.White, InvokeColor(levelType!, getColor!, "Info"));
        Assert.Equal(ConsoleColor.Yellow, InvokeColor(levelType!, getColor!, "Warn"));
        Assert.Equal(ConsoleColor.Red, InvokeColor(levelType!, getColor!, "Error"));
    }

    [Fact]
    public void FullQueueDropsEntriesAndReportsAggregatedWarning() {
        using var writer = new BlockingTextWriter();
        using var capture = new ConsoleCapture(writer);
        using var logger = new ConsoleLogger(queueCapacity: 1,
                                             enqueueRetryDelayMs: 5,
                                             maxEnqueueWaitMs: 20,
                                             shutdownFlushTimeoutMs: 4000);

        logger.Info("First");
        Assert.True(writer.WaitForFirstWriteStarted(TimeSpan.FromSeconds(1)), "Writer thread did not start in time.");

        logger.Info("Second");

        var stopwatch = Stopwatch.StartNew();
        logger.Info("Third");
        stopwatch.Stop();

        writer.Release();
        logger.Dispose();

        Assert.True(stopwatch.ElapsedMilliseconds < 80,
                    $"Overflow path blocked too long: {stopwatch.ElapsedMilliseconds}ms");

        var output = capture.GetContent();
        Assert.Contains("log entries dropped", output, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DisposeIsIdempotent() {
        using var capture = new ConsoleCapture();
        var logger = new ConsoleLogger();

        logger.Info("Test");
        logger.Dispose();
        logger.Dispose();
    }

    [Fact]
    public void MinimumLevelFiltersLowerSeverityMessages() {
        using var capture = new ConsoleCapture();
        using var logger = new ConsoleLogger();
        logger.MinimumLevel = LogEventLevel.Warning;

        logger.Info("Should not be written");
        logger.Warn("Should be written");

        logger.Dispose();

        var output = capture.GetContent();
        Assert.DoesNotContain("Should not be written", output, StringComparison.Ordinal);
        Assert.Contains("Should be written", output, StringComparison.Ordinal);
    }

    [Fact]
    public void TypedOverloadsAllocateLessThanArrayOverloadSmokeTest() {
        const int iterations = 5000;
        const string first = "alpha";
        const string second = "beta";

        for (var i = 0; i < 256; i++) {
            ConsoleLogger.RenderTemplateForTesting("Warmup {A} {B}", first, second);
            ConsoleLogger.RenderTemplateForTesting("Warmup {A} {B}", new object[] { first, second });
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var beforeTyped = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < iterations; i++)
            _ = ConsoleLogger.RenderTemplateForTesting("Typed {A} {B}", first, second);
        var typedAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeTyped;

        var beforeArray = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < iterations; i++)
            _ = ConsoleLogger.RenderTemplateForTesting("Array {A} {B}", new object[] { first, second });
        var arrayAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeArray;

        Assert.True(typedAllocated < arrayAllocated,
                    $"Expected typed overloads to allocate less (typed: {typedAllocated}, array: {arrayAllocated}).");
    }

    private static ConsoleColor InvokeColor(Type levelType, MethodInfo getColorMethod, string levelName) {
        var level = Enum.Parse(levelType, levelName);
        var color = getColorMethod.Invoke(null, [level]);
        Assert.NotNull(color);
        return (ConsoleColor)color!;
    }

    private static int FindIndex(IReadOnlyList<string> lines, string contains) {
        for (var i = 0; i < lines.Count; i++) {
            if (lines[i].Contains(contains, StringComparison.Ordinal))
                return i;
        }

        return -1;
    }

    private sealed class ConsoleCapture : IDisposable {
        private readonly TextWriter originalOut;
        private readonly ConsoleColor originalColor;
        private readonly TextWriter writer;

        public ConsoleCapture() : this(new StringWriter(CultureInfo.InvariantCulture)) { }

        public ConsoleCapture(TextWriter writer) {
            originalOut = Console.Out;
            originalColor = Console.ForegroundColor;
            this.writer = writer;
            Console.SetOut(writer);
        }

        public string GetContent() {
            if (writer is StringWriter stringWriter)
                return stringWriter.ToString();

            if (writer is BlockingTextWriter blocking)
                return blocking.GetContent();

            return string.Empty;
        }

        public IReadOnlyList<string> GetLines() {
            var content = GetContent();
            return content.Split(Environment.NewLine,
                                 StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }

        public void Dispose() {
            Console.SetOut(originalOut);
            Console.ForegroundColor = originalColor;
            writer.Dispose();
        }
    }

    private sealed class BlockingTextWriter : TextWriter {
        private readonly StringBuilder buffer = new();
        private readonly object sync = new();
        private readonly ManualResetEventSlim releaseGate = new(initialState: false);
        private readonly ManualResetEventSlim firstWriteStarted = new(initialState: false);

        public override Encoding Encoding => Encoding.UTF8;

        public override void WriteLine(string? value) {
            firstWriteStarted.Set();
            releaseGate.Wait();

            lock (sync) {
                buffer.AppendLine(value);
            }
        }

        public bool WaitForFirstWriteStarted(TimeSpan timeout) => firstWriteStarted.Wait(timeout);

        public void Release() => releaseGate.Set();

        public string GetContent() {
            lock (sync) {
                return buffer.ToString();
            }
        }

        protected override void Dispose(bool disposing) {
            if (disposing) {
                releaseGate.Set();
                releaseGate.Dispose();
                firstWriteStarted.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}

