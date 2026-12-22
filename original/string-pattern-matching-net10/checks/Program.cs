using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BenchmarkDotNet.Attributes;

var expected = new Dictionary<string, bool>
{
    [""] = false,
    ["a@m"] = true,
    ["admin@company.com"] = true,
    ["LONG_EMAIL"] = true,
    ["wrong_start_and_end"] = false
};

// Read the same methods and input labels that BenchmarkDotNet discovers.
var type = typeof(StringPerformanceBenchmark);
var inputs = type.GetProperty(nameof(StringPerformanceBenchmark.EmailInput))!
    .GetCustomAttribute<ParamsAttribute>()!.Values.Cast<string>().ToArray();
var methods = type.GetMethods().Where(m => m.IsDefined(typeof(BenchmarkAttribute))).ToArray();

if (methods.Length != 9 || inputs.Length != 5 || !expected.Keys.ToHashSet().SetEquals(inputs))
    throw new InvalidOperationException("The article contains nine benchmarks and five inputs.");

foreach (string input in inputs)
{
    var benchmark = new StringPerformanceBenchmark { EmailInput = input };
    benchmark.Setup();

    foreach (var method in methods)
    {
        var matches = method.CreateDelegate<Func<bool>>(benchmark);
        if (matches() != expected[input])
            throw new InvalidOperationException($"{method.Name} failed for \"{input}\".");
    }
}

Console.WriteLine($"Passed all {methods.Length * inputs.Length} cases from the article.");
