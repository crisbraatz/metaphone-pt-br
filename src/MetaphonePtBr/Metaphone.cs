using System;
using System.Diagnostics.CodeAnalysis;

namespace MetaphonePtBr;

/// <summary>Creates phonetic tokens for individual Brazilian Portuguese words.</summary>
public static class Metaphone
{
    /// <summary>Encodes a supported word as a deterministic phonetic token.</summary>
    /// <param name="word">One word containing supported letters and accent forms.</param>
    /// <returns>The phonetic token, which can be empty for a valid word.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="word"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="word"/> is empty or contains unsupported characters.</exception>
    public static string Encode(string word)
    {
#if NET10_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(word);
#else
        if (word is null)
        {
            throw new ArgumentNullException(nameof(word));
        }
#endif

        if (TryEncode(word, out string? token))
        {
            return token;
        }

        throw new ArgumentException("Expected one word containing only supported letters and accent forms.", nameof(word));
    }

    /// <summary>Attempts to encode one supported word as a deterministic phonetic token.</summary>
    /// <param name="word">One word containing supported letters and accent forms.</param>
    /// <param name="token">The phonetic token on success, or null for invalid input.</param>
    /// <returns>True for a valid word, including when its token is empty.</returns>
    public static bool TryEncode(string? word, [NotNullWhen(true)] out string? token)
    {
        if (word is null || word.Length == 0)
        {
            token = null;
            return false;
        }

        token = PhoneticEncoder.Encode(word);
        return token is not null;
    }
}
