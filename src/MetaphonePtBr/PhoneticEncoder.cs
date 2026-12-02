using System;

#if NET10_0_OR_GREATER
using CharacterBuffer = System.Span<char>;
#else
using CharacterBuffer = char[];
#endif

namespace MetaphonePtBr;

internal static class PhoneticEncoder
{
    private const int ShortWordLimit = 256;

    internal static string? Encode(string word)
    {
        if (word.Length > ShortWordLimit)
        {
            return EncodeLongWord(word);
        }

#if NET10_0_OR_GREATER
        CharacterBuffer letters = stackalloc char[word.Length];
        CharacterBuffer characters = stackalloc char[word.Length * 2];
#else
        CharacterBuffer letters = new char[word.Length];
        CharacterBuffer characters = new char[word.Length * 2];
#endif
        int length = Normalize(word, letters);
        if (length == 0)
        {
            return null;
        }

        var token = new TokenBuffer(characters);
        ApplyRules(letters, length, ref token);
        return token.CreateToken();
    }

    private static string? EncodeLongWord(string word)
    {
        // Validate before reserving storage for a long input.
        int length = 0;
        for (int index = 0; index < word.Length; index++)
        {
            if (NormalizeLetter(word, ref index) == '\0')
            {
                return null;
            }

            length++;
        }

        CharacterBuffer letters = new char[length];
        Normalize(word, letters);

        // Long words may emit very little. Allocate token storage only as needed.
#if NET10_0_OR_GREATER
        var token = new TokenBuffer(default);
#else
        var token = new TokenBuffer(Array.Empty<char>());
#endif
        ApplyRules(letters, length, ref token);
        return token.CreateToken();
    }

    private static int Normalize(string word, CharacterBuffer letters)
    {
        int written = 0;
        for (int index = 0; index < word.Length; index++)
        {
            char letter = NormalizeLetter(word, ref index);
            if (letter == '\0')
            {
                return 0;
            }

            letters[written++] = letter;
        }

        return written;
    }

    private static char NormalizeLetter(string word, ref int index)
    {
        char letter = word[index];
        if (letter is >= 'a' and <= 'z')
        {
            letter = (char)(letter - ('a' - 'A'));
        }

        if (letter is >= 'A' and <= 'Z')
        {
            if (index + 1 < word.Length && TryApplyAccent(letter, word[index + 1], out char accented))
            {
                index++;
                return accented;
            }

            return letter;
        }

        // Match the permitted repertoire before folding accents or case.
        return letter switch
        {
            'Á' or 'À' or 'Â' or 'Ã' or 'á' or 'à' or 'â' or 'ã' => 'A',
            'É' or 'Ê' or 'é' or 'ê' => 'E',
            'Í' or 'í' => 'I',
            'Ó' or 'Ô' or 'Õ' or 'ó' or 'ô' or 'õ' => 'O',
            'Ú' or 'Ü' or 'ú' or 'ü' => 'U',
            'Ç' or 'ç' => 'Ç',
            _ => '\0',
        };
    }

    private static bool TryApplyAccent(char letter, char mark, out char accented)
    {
        accented = letter;
        switch (mark)
        {
            case '\u0300':
                return letter == 'A';
            case '\u0301':
                return IsVowel(letter);
            case '\u0302':
                return letter is 'A' or 'E' or 'O';
            case '\u0303':
                return letter is 'A' or 'O';
            case '\u0308':
                return letter == 'U';
            case '\u0327' when letter == 'C':
                accented = 'Ç';
                return true;
            default:
                return false;
        }
    }

    private static void ApplyRules(CharacterBuffer letters, int length, ref TokenBuffer token)
    {
        for (int index = 0; index < length; index++)
        {
            char letter = letters[index];
            char next = index + 1 < length ? letters[index + 1] : '\0';
            char afterNext = index + 2 < length ? letters[index + 2] : '\0';

            switch (letter)
            {
                case 'C':
                    if (next == 'H')
                    {
                        token.Append(afterNext == 'R' ? 'K' : 'X');
                        index++;
                    }
                    else if (next is not ('Q' or 'K'))
                    {
                        token.Append(next is 'E' or 'I' ? 'S' : 'K');
                    }

                    break;
                case 'Ç':
                    token.Append('S');
                    break;
                case 'G':
                    if (next == 'H')
                    {
                        if (!IsVowel(afterNext))
                        {
                            token.Append('G');
                        }

                        token.Append('J');
                        index++;
                    }
                    else
                    {
                        token.Append(next is 'E' or 'I' ? 'J' : 'G');
                    }

                    break;
                case 'H':
                    if (index == 0 && IsVowel(next))
                    {
                        token.Append(next);
                        index++;
                    }

                    break;
                case 'L':
                    if (next == 'H')
                    {
                        index++;
                    }
                    else if (index == 0 || IsVowel(next))
                    {
                        token.Append('L');
                    }

                    break;
                case 'N':
                    if (next == '\0')
                    {
                        token.Append('M');
                    }
                    else if (next != 'H' && (index == 0 || letters[index - 1] != 'N'))
                    {
                        token.Append('N');
                    }

                    break;
                case 'P':
                    token.Append(next == 'H' ? 'F' : 'P');
                    break;
                case 'Q':
                    token.Append('K');
                    break;
                case 'R':
                    if (index == 0 || next == '\0')
                    {
                        break;
                    }

                    if (next == 'R')
                    {
                        index++;
                    }
                    else
                    {
                        token.Append('R');
                    }

                    break;
                case 'S':
                    ApplyS(letters, next, afterNext, ref token, ref index);
                    break;
                case 'W':
                    if (IsVowel(next) || next is 'L' or 'R')
                    {
                        token.Append('V');
                    }

                    break;
                case 'X':
                    ApplyX(letters, next, ref token, ref index);
                    break;
                case 'Y':
                    token.Append('I');
                    break;
                case 'Z':
                    token.Append(next == '\0' ? 'S' : 'Z');
                    break;
                case 'A' or 'E' or 'I' or 'O' or 'U':
                    if (index == 0)
                    {
                        token.Append(letter);
                    }

                    break;
                default:
                    token.Append(letter);
                    break;
            }
        }
    }

    private static void ApplyS(CharacterBuffer letters, char next, char afterNext, ref TokenBuffer token, ref int index)
    {
        switch (next)
        {
            case 'S':
                token.Append('S');
                index++;
                break;
            case 'H':
                token.Append('X');
                index++;
                break;
            case 'C':
                if (afterNext == 'H')
                {
                    token.Append('X');
                    index += 2;
                    break;
                }

                token.Append('S');
                if (afterNext is 'A' or 'O' or 'U')
                {
                    token.Append('K');
                }

                index++;
                break;
            default:
                token.Append(index > 0 && IsVowel(letters[index - 1]) && IsVowel(next) ? 'Z' : 'S');
                break;
        }
    }

    private static void ApplyX(CharacterBuffer letters, char next, ref TokenBuffer token, ref int index)
    {
        if (next == '\0' || index == 0)
        {
            token.Append('X');
            return;
        }

        char previous = letters[index - 1];
        if (previous == 'E')
        {
            if (index == 1 && IsVowel(next))
            {
                token.Append('Z');
            }
            else if (next is 'E' or 'I')
            {
                token.Append('X');
            }
            else if (next is 'C' or 'P' or 'T')
            {
                token.Append('S');
                if (next == 'C')
                {
                    index++;
                }
            }
            else
            {
                token.Append('K');
                token.Append('S');
            }

            return;
        }

        if (IsVowel(previous) && (index == 1 || letters[index - 2] is not ('A' or 'E' or 'I' or 'O' or 'U' or 'C' or 'K' or 'G' or 'L' or 'R' or 'X')))
        {
            token.Append('K');
            token.Append('S');
            return;
        }

        token.Append('X');
    }

    private static bool IsVowel(char letter) => letter is 'A' or 'E' or 'I' or 'O' or 'U';

    private ref struct TokenBuffer(CharacterBuffer characters)
    {
        private CharacterBuffer _characters = characters;
        private int _length;

        internal void Append(char character)
        {
            if (_length == _characters.Length)
            {
                Grow();
            }

            _characters[_length++] = character;
        }

        internal readonly string CreateToken()
        {
#if NET10_0_OR_GREATER
            return new string(_characters[.._length]);
#else
            return new string(_characters, 0, _length);
#endif
        }

        private void Grow()
        {
            // Use long arithmetic so doubling a large buffer cannot wrap around.
            int capacity = _length == 0 ? 64 : (int)Math.Min((long)_length * 2, int.MaxValue);
            char[] larger = new char[capacity];
#if NET10_0_OR_GREATER
            _characters.CopyTo(larger);
#else
            Array.Copy(_characters, larger, _length);
#endif
            _characters = larger;
        }
    }
}
