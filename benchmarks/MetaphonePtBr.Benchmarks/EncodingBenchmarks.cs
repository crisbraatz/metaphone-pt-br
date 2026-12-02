using System.Collections.Generic;
using BenchmarkDotNet.Attributes;

namespace MetaphonePtBr.Benchmarks;

/// <summary>Measures the two public entry points over representative supported words.</summary>
public class EncodingBenchmarks
{
    /// <summary>Gets the representative ASCII, Unicode, and long inputs.</summary>
    public static IEnumerable<string> Words =>
    [
        "Casa",
        "Cristopher",
        "Cora\u00E7\u00E3o",
        "Corac\u0327a\u0303o",
        "Otorrinolaringologista",
        new string('B', 512),
    ];

    /// <summary>Gets or sets the input supplied outside the measured operation.</summary>
    [ParamsSource(nameof(Words))]
    public string Word { get; set; } = string.Empty;

    /// <summary>Measures encoding through the throwing API.</summary>
    [Benchmark]
    public string Encode()
    {
        return Metaphone.Encode(Word);
    }

    /// <summary>Measures encoding through the try-pattern API.</summary>
    [Benchmark]
    public string? TryEncode()
    {
        Metaphone.TryEncode(Word, out string? token);
        return token;
    }
}
