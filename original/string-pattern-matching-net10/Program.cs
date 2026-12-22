using System;
using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<StringPerformanceBenchmark>();

[ShortRunJob]
[MemoryDiagnoser]
[RankColumn]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[DisassemblyDiagnoser(printSource: true, maxDepth: 3)]
public partial class StringPerformanceBenchmark
{
    [Params("", "a@m", "admin@company.com", "LONG_EMAIL",
        "wrong_start_and_end")]
    public string EmailInput { get; set; } = string.Empty;

    private string _email = string.Empty;
    private static readonly Regex EmailRegexGenerated = MyRegex();
    private static readonly Regex EmailRegexCompiled =
        new(@"^a.*m$", RegexOptions.Compiled);

    [GlobalSetup]
    public void Setup()
    {
        _email = EmailInput == "LONG_EMAIL"
            ? "a" + new string('n', 2000) + "m"
            : EmailInput;
    }

    [Benchmark]
    public bool UseMethods() =>
        _email.StartsWith("a") && _email.EndsWith("m");

    [Benchmark(Baseline = true)]
    public bool UseMethodsOrdinal() =>
        _email.StartsWith("a", StringComparison.Ordinal) &&
        _email.EndsWith("m", StringComparison.Ordinal);

    [Benchmark]
    public bool ViaCharMethods() =>
        _email.StartsWith('a') && _email.EndsWith('m');

    [Benchmark]
    public bool UseIndexer() =>
        _email.Length > 0 && _email[0] == 'a' && _email[^1] == 'm';

    [Benchmark]
    public bool UseListPattern() => _email is ['a', .., 'm'];

    [Benchmark]
    public bool ViaSpan()
    {
        ReadOnlySpan<char> span = _email.AsSpan();
        return span is ['a', .., 'm'];
    }

    [Benchmark]
    public bool ViaSpanDirect()
    {
        var span = _email.AsSpan();
        return span.Length > 0 && span[0] == 'a' && span[^1] == 'm';
    }

    [Benchmark]
    public bool ViaCompiledRegex() =>
        EmailRegexCompiled.IsMatch(_email);

    [Benchmark]
    public bool ViaGeneratedRegex() =>
        EmailRegexGenerated.IsMatch(_email);

    [GeneratedRegex(@"^a.*m$")]
    private static partial Regex MyRegex();
}
