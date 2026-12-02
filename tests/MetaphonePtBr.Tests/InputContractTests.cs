using System;
using System.Globalization;
using System.Linq;

namespace MetaphonePtBr.Tests;

/// <summary>Checks the input grammar and results of both public operations.</summary>
public sealed class InputContractTests
{
    /// <summary>Examples that violate the single-word input grammar.</summary>
    public static TheoryData<string> InvalidWords => new()
    {
        "",
        " ",
        "Maria Silva",
        " Ana",
        "Ana ",
        "Ana\tMaria",
        "Ana\r\nMaria",
        "Ana\u00A0Maria",
        "Ana\u200B",
        "Ana-Maria",
        "Ana'Maria",
        "Ana\u2019Maria",
        "Ana1",
        "Ana\u0661",
        "Ana!",
        "Ana\0",
        "Ana\u0001",
        "Ana\uFEFF",
        "Ana\U0001F600",
        "Ana\U00010400",
        "Ana\uD800",
        "Ana\uDC00",
        "A\uD800n",
        "Æ",
        "œ",
        "ß",
        "ﬃ",
        "ª",
        "º",
        "K",
        "Å",
        "ſ",
        "Ａ",
        "Α",
        "ı",
        "İ",
        "Ä",
        "Ā",
        "È",
        "Ë",
        "Î",
        "Ì",
        "Ò",
        "Ö",
        "Ù",
        "Û",
        "Ñ",
        "Š",
        "a\u0308",
        "e\u0303",
        "i\u0302",
        "o\u0300",
        "u\u0303",
        "c\u0301",
        "b\u0301",
        "a\u0327",
        "a\u0341",
        "\u0301",
        "\u0301Ana",
        "a\u0301\u0301",
        "a\u0301\u0300",
        "a\u0300\u0301",
        "Á\u0301",
        "ç\u0327",
        "Anh\u0301",
    };

    /// <summary>All supported accents in canonical forms, with expected tokens.</summary>
    public static TheoryData<string, string, string> SupportedAccents => new()
    {
        { "Á", "A\u0301", "A" },
        { "À", "A\u0300", "A" },
        { "Â", "A\u0302", "A" },
        { "Ã", "A\u0303", "A" },
        { "É", "E\u0301", "E" },
        { "Ê", "E\u0302", "E" },
        { "Í", "I\u0301", "I" },
        { "Ó", "O\u0301", "O" },
        { "Ô", "O\u0302", "O" },
        { "Õ", "O\u0303", "O" },
        { "Ú", "U\u0301", "U" },
        { "Ü", "U\u0308", "U" },
        { "Ç", "C\u0327", "S" },
    };

    /// <summary>Checks the null-input contract for both methods.</summary>
    [Fact]
    public void RejectsNull()
    {
        Assert.Throws<ArgumentNullException>("word", () => Metaphone.Encode(null!));
        Assert.False(Metaphone.TryEncode(null, out string? token));
        Assert.Null(token);
    }

    /// <summary>Checks error signaling for non-null invalid inputs.</summary>
    [Theory]
    [MemberData(nameof(InvalidWords), DisableDiscoveryEnumeration = true)]
    public void RejectsInvalidWords(string word)
    {
        Assert.Throws<ArgumentException>(nameof(word), () => Metaphone.Encode(word));
        Assert.False(Metaphone.TryEncode(word, out string? token));
        Assert.Null(token);
    }

    /// <summary>Checks case and canonical-equivalence invariance.</summary>
    [Theory]
    [MemberData(nameof(SupportedAccents))]
    public void FoldsAccentsInBothCases(string precomposed, string decomposed, string expected)
    {
        AssertToken(precomposed, expected);
        AssertToken(decomposed, expected);
        AssertToken(precomposed.ToLowerInvariant(), expected);
        AssertToken(decomposed.ToLowerInvariant(), expected);
    }

    /// <summary>Checks accent folding around phonetic clusters.</summary>
    [Theory]
    [InlineData("AÇAÍ", "AS")]
    [InlineData("ac\u0327ai\u0301", "AS")]
    [InlineData("Cí", "S")]
    [InlineData("Ci\u0301", "S")]
    [InlineData("Gi\u0301", "J")]
    [InlineData("a\u0301sa\u0300", "AZ")]
    [InlineData("c\u0327ha", "S")]
    [InlineData("ha\u0301", "A")]
    public void AppliesRulesAfterFoldingAccents(string word, string expected)
    {
        AssertToken(word, expected);
    }

    /// <summary>Checks behavior under Turkish casing rules.</summary>
    [Fact]
    public void IgnoresCulture()
    {
        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        CultureInfo originalUICulture = CultureInfo.CurrentUICulture;

        try
        {
            var culture = CultureInfo.GetCultureInfo("tr-TR");
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            AssertToken("Iris", "IRS");
            AssertToken("iris", "IRS");
            AssertToken("i\u0301ris", "IRS");
            AssertToken("Cristofer", "KRSTF");
            Assert.False(Metaphone.TryEncode("ı", out string? dotlessToken));
            Assert.Null(dotlessToken);
            Assert.False(Metaphone.TryEncode("İ", out string? dottedToken));
            Assert.Null(dottedToken);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUICulture;
        }
    }

    /// <summary>Checks repeated long inputs and validation through the last character.</summary>
    [Theory]
    [InlineData(1024)]
    [InlineData(8192)]
    public void EncodesLongWordsAndRejectsInvalidSuffixes(int repetitions)
    {
        const string Group = "beXác\u0327";
        string word = string.Concat(Enumerable.Repeat(Group, repetitions));
        string expected = string.Concat(Enumerable.Repeat("BKSS", repetitions));

        AssertToken(word, expected);
        Assert.False(Metaphone.TryEncode(word + "!", out string? token));
        Assert.Null(token);
        Assert.Throws<ArgumentException>(nameof(word), () => Metaphone.Encode(word + "!"));
    }

    /// <summary>Checks nonempty and empty tokens around the short-word buffer limit.</summary>
    [Theory]
    [InlineData(255)]
    [InlineData(256)]
    [InlineData(257)]
    public void EncodesWordsNearBufferLimit(int normalizedLength)
    {
        string prefix = new('B', normalizedLength - 4);
        string expected = prefix + "KSS";

        AssertToken(prefix + "EXÁZ", expected);
        AssertToken(prefix + "EXa\u0301Z", expected);
        AssertToken(new string('H', normalizedLength), string.Empty);
    }

    /// <summary>Checks that a long token can grow beyond the source word length.</summary>
    [Fact]
    public void AllowsLongerTokensThanWords()
    {
        const int Repetitions = 1024;
        string word = "EXB" + string.Concat(Enumerable.Repeat("GH", Repetitions));
        string expected = "EKSB" + string.Concat(Enumerable.Repeat("GJ", Repetitions));

        AssertToken(word, expected);
    }

    /// <summary>Checks invalid suffixes even when the preceding letters emit nothing.</summary>
    [Fact]
    public void RejectsInvalidSuffixAfterBypassedLetters()
    {
        string bypassed = new('H', 1024);
        string word = bypassed + "?";

        AssertToken(bypassed, string.Empty);
        Assert.Throws<ArgumentException>(nameof(word), () => Metaphone.Encode(word));
        Assert.False(Metaphone.TryEncode(word, out string? token));
        Assert.Null(token);
    }

    private static void AssertToken(string word, string expected)
    {
        Assert.Equal(expected, Metaphone.Encode(word));
        Assert.True(Metaphone.TryEncode(word, out string? token));
        Assert.Equal(expected, token);
    }
}
