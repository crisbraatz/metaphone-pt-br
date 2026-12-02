namespace MetaphonePtBr.Tests;

/// <summary>Checks literal phonetic tokens for positional rules and overlapping clusters.</summary>
public sealed class PhoneticRuleTests
{
    /// <summary>C palatalization, CH and CHR, skipped C, and cedilla.</summary>
    public static TheoryData<string, string> CAndCedilla => new()
    {
        { "C", "K" },
        { "AC", "AK" },
        { "CB", "KB" },
        { "CA", "K" },
        { "CE", "S" },
        { "CI", "S" },
        { "CO", "K" },
        { "CU", "K" },
        { "CQ", "K" },
        { "CQA", "K" },
        { "CK", "K" },
        { "CKA", "K" },
        { "CH", "X" },
        { "CHA", "X" },
        { "ACH", "AX" },
        { "CHR", "K" },
        { "CHRA", "KR" },
        { "BACHRA", "BKR" },
        { "CHB", "XB" },
        { "Ç", "S" },
        { "AÇ", "AS" },
        { "AÇA", "AS" },
        { "CC", "KK" },
        { "CCH", "KX" },
        { "CÇ", "KS" },
        { "ÇH", "S" },
    };

    /// <summary>G palatalization and GH before vowels, consonants, and the end of the word.</summary>
    public static TheoryData<string, string> G => new()
    {
        { "G", "G" },
        { "GA", "G" },
        { "GE", "J" },
        { "GI", "J" },
        { "GO", "G" },
        { "GU", "G" },
        { "GH", "GJ" },
        { "GHA", "J" },
        { "GHE", "J" },
        { "GHI", "J" },
        { "GHO", "J" },
        { "GHU", "J" },
        { "GHBA", "GJB" },
        { "GHB", "GJB" },
        { "GHÇA", "GJS" },
        { "GHRA", "GJR" },
        { "BGHA", "BJ" },
        { "AGHE", "AJ" },
        { "GHHA", "GJ" },
    };

    /// <summary>Initial H before a vowel and silent H elsewhere.</summary>
    public static TheoryData<string, string> H => new()
    {
        { "H", "" },
        { "HA", "A" },
        { "HE", "E" },
        { "HI", "I" },
        { "HO", "O" },
        { "HU", "U" },
        { "HBA", "B" },
        { "AHA", "A" },
        { "BHA", "B" },
        { "AHH", "A" },
        { "HHA", "" },
        { "HHHA", "" },
    };

    /// <summary>Initial L, L before vowels, and silent LH or noninitial L.</summary>
    public static TheoryData<string, string> L => new()
    {
        { "L", "L" },
        { "LA", "L" },
        { "LB", "LB" },
        { "AL", "A" },
        { "BLA", "BL" },
        { "BLB", "BB" },
        { "LH", "" },
        { "ALHA", "A" },
        { "BLH", "B" },
        { "BLHA", "B" },
        { "LL", "L" },
        { "LLA", "LL" },
        { "ALL", "A" },
        { "LLH", "L" },
    };

    /// <summary>Final N, nasal digraphs, and repeated N.</summary>
    public static TheoryData<string, string> N => new()
    {
        { "N", "M" },
        { "AN", "AM" },
        { "BN", "BM" },
        { "NA", "N" },
        { "NB", "NB" },
        { "NH", "" },
        { "ANHA", "A" },
        { "BNHA", "B" },
        { "NN", "NM" },
        { "ANNA", "AN" },
        { "BNN", "BNM" },
        { "NNN", "NM" },
        { "NNNN", "NM" },
        { "NNH", "N" },
        { "NHN", "M" },
    };

    /// <summary>P alone and next to H.</summary>
    public static TheoryData<string, string> P => new()
    {
        { "P", "P" },
        { "PA", "P" },
        { "PB", "PB" },
        { "PH", "F" },
        { "PHA", "F" },
        { "APHA", "AF" },
        { "PHPH", "FF" },
        { "BPHA", "BF" },
    };

    /// <summary>T alone and next to H.</summary>
    public static TheoryData<string, string> T => new()
    {
        { "T", "T" },
        { "TA", "T" },
        { "TB", "TB" },
        { "TH", "T" },
        { "THA", "T" },
        { "ATHA", "AT" },
        { "THTH", "TT" },
        { "BTHA", "BT" },
    };

    /// <summary>Q before vowels and cedilla.</summary>
    public static TheoryData<string, string> Q => new()
    {
        { "Q", "K" },
        { "QA", "K" },
        { "QI", "K" },
        { "QU", "K" },
        { "CAÇA", "KS" },
    };

    /// <summary>Initial, medial, and final R, including repeated R.</summary>
    public static TheoryData<string, string> R => new()
    {
        { "R", "" },
        { "RA", "" },
        { "RB", "B" },
        { "AR", "A" },
        { "ARR", "A" },
        { "ARRA", "A" },
        { "ARRB", "AB" },
        { "ARRRA", "AR" },
        { "BR", "B" },
        { "BRA", "BR" },
        { "BRB", "BRB" },
        { "BARA", "BR" },
        { "BARB", "BRB" },
        { "BRRA", "B" },
        { "RR", "" },
        { "RRA", "R" },
        { "RRB", "RB" },
        { "ARHA", "AR" },
        { "RRR", "" },
        { "RRRR", "" },
    };

    /// <summary>Initial, intervocalic, and final S, including SS and SH.</summary>
    public static TheoryData<string, string> S => new()
    {
        { "S", "S" },
        { "SA", "S" },
        { "AS", "AS" },
        { "ASA", "AZ" },
        { "ASE", "AZ" },
        { "ASI", "AZ" },
        { "ASO", "AZ" },
        { "ASU", "AZ" },
        { "ASB", "ASB" },
        { "SSA", "S" },
        { "ASSA", "AS" },
        { "SSS", "SS" },
        { "SSSA", "SS" },
        { "SH", "X" },
        { "ASHA", "AX" },
        { "SHHA", "X" },
    };

    /// <summary>SC before vowels, H, other consonants, and the end of the word.</summary>
    public static TheoryData<string, string> ScClusters => new()
    {
        { "SC", "S" },
        { "SCA", "SK" },
        { "SCE", "S" },
        { "SCI", "S" },
        { "SCO", "SK" },
        { "SCU", "SK" },
        { "SCH", "X" },
        { "SCHA", "X" },
        { "SCB", "SB" },
        { "SCBA", "SB" },
        { "SCK", "SK" },
        { "SCQ", "SK" },
        { "SCC", "SK" },
        { "SCÇ", "SS" },
        { "SCN", "SM" },
        { "ASCAS", "ASKS" },
        { "ASCE", "AS" },
        { "ASCH", "AX" },
        { "ASCRA", "ASR" },
    };

    /// <summary>W before vowels and consonants and at the end of the word.</summary>
    public static TheoryData<string, string> W => new()
    {
        { "W", "" },
        { "WA", "V" },
        { "WE", "V" },
        { "WI", "V" },
        { "WO", "V" },
        { "WU", "V" },
        { "WL", "V" },
        { "WLA", "VL" },
        { "WR", "V" },
        { "WRA", "VR" },
        { "WB", "B" },
        { "WBA", "B" },
        { "AW", "A" },
        { "BAW", "B" },
        { "BAWLA", "BVL" },
        { "WÇA", "S" },
        { "WW", "" },
        { "WWA", "V" },
    };

    /// <summary>Y as an initial or medial letter.</summary>
    public static TheoryData<string, string> Y => new()
    {
        { "Y", "I" },
        { "YA", "I" },
        { "AY", "AI" },
        { "AYA", "AI" },
        { "YI", "I" },
    };

    /// <summary>Z at and away from the end of the word.</summary>
    public static TheoryData<string, string> Z => new()
    {
        { "Z", "S" },
        { "ZA", "Z" },
        { "AZ", "AS" },
        { "AZA", "AZ" },
        { "ZZ", "ZS" },
        { "ZZZ", "ZZS" },
    };

    /// <summary>Initial, medial, and final X.</summary>
    public static TheoryData<string, string> XAtWordBoundaries => new()
    {
        { "X", "X" },
        { "AX", "AX" },
        { "EX", "EX" },
        { "EXA", "EZ" },
        { "EXE", "EZ" },
        { "EXI", "EZ" },
        { "EXO", "EZ" },
        { "EXU", "EZ" },
        { "AXA", "AKS" },
        { "AXB", "AKSB" },
        { "AXC", "AKSK" },
        { "AXÇ", "AKSS" },
    };

    /// <summary>Interior EX before a vowel and at the end of the word.</summary>
    public static TheoryData<string, string> XAfterE => new()
    {
        { "BEX", "BX" },
        { "BEXA", "BKS" },
        { "BEXE", "BX" },
        { "BEXI", "BX" },
        { "BEXO", "BKS" },
        { "BEXU", "BKS" },
        { "AEXA", "AKS" },
        { "AEXI", "AX" },
    };

    /// <summary>Initial EX before each consonant class, including skipped C.</summary>
    public static TheoryData<string, string> XBeforeConsonants => new()
    {
        { "EXC", "ES" },
        { "EXCE", "ES" },
        { "EXCA", "ES" },
        { "EXCH", "ES" },
        { "EXÇ", "EKSS" },
        { "EXÇE", "EKSS" },
        { "EXK", "EKSK" },
        { "EXQ", "EKSK" },
        { "EXP", "ESP" },
        { "EXPA", "ESP" },
        { "EXT", "EST" },
        { "EXTH", "EST" },
        { "EXB", "EKSB" },
        { "EXBA", "EKSB" },
        { "EXS", "EKSS" },
        { "EXSA", "EKSS" },
        { "EXH", "EKS" },
        { "EXHA", "EKS" },
        { "EXX", "EKSX" },
        { "EXXA", "EKSX" },
    };

    /// <summary>Interior EX before each consonant class.</summary>
    public static TheoryData<string, string> InteriorXAfterE => new()
    {
        { "BEXC", "BS" },
        { "BEXCH", "BS" },
        { "BEXT", "BST" },
        { "BEXP", "BSP" },
        { "BEXB", "BKSB" },
        { "BEXH", "BKS" },
        { "BEXÇ", "BKSS" },
        { "BEXK", "BKSK" },
    };

    /// <summary>X mappings after a vowel and a letter that yields X.</summary>
    public static TheoryData<string, string> XAfterVowelAndSofteningLetter => new()
    {
        { "AAXA", "AX" },
        { "EAXA", "EX" },
        { "IAXA", "IX" },
        { "OAXA", "OX" },
        { "UAXA", "UX" },
        { "CAXA", "KX" },
        { "KAXA", "KX" },
        { "GAXA", "GX" },
        { "LAXA", "LX" },
        { "RAXA", "X" },
        { "XAXA", "XX" },
    };

    /// <summary>X mappings after a vowel and a letter that yields KS.</summary>
    public static TheoryData<string, string> XAfterVowelAndHardeningLetter => new()
    {
        { "DAXA", "DKS" },
        { "FAXA", "FKS" },
        { "MAXA", "MKS" },
        { "NAXA", "NKS" },
        { "PAXA", "PKS" },
        { "QAXA", "KKS" },
        { "SAXA", "SKS" },
        { "TAXA", "TKS" },
        { "VAXA", "VKS" },
        { "ZAXA", "ZKS" },
    };

    /// <summary>X mappings with other preceding letters and vowels.</summary>
    public static TheoryData<string, string> OtherXContexts => new()
    {
        { "DAZA", "DZ" },
        { "DAX", "DX" },
        { "DEXA", "DKS" },
        { "DEXE", "DX" },
        { "DIXA", "DKS" },
        { "DOXA", "DKS" },
        { "DUXA", "DKS" },
        { "DBXA", "DBX" },
        { "BAXA", "BKS" },
        { "JAXA", "JKS" },
        { "HAXA", "AKS" },
        { "WAXA", "VKS" },
        { "YAXA", "IKS" },
        { "ÇAXA", "SKS" },
    };

    /// <summary>Adjacent rule matches around X.</summary>
    public static TheoryData<string, string> OverlappingXContexts => new()
    {
        { "DAEXA", "DKS" },
        { "BEXEXA", "BXKS" },
        { "BECXA", "BKX" },
        { "EXR", "EKS" },
        { "EXRA", "EKSR" },
        { "EXNH", "EKS" },
        { "EXRRA", "EKS" },
    };

    /// <summary>Initial and medial vowels and consonants that keep their spelling.</summary>
    public static TheoryData<string, string> VowelsAndUnchangedConsonants => new()
    {
        { "A", "A" },
        { "E", "E" },
        { "I", "I" },
        { "O", "O" },
        { "U", "U" },
        { "AEIOU", "A" },
        { "BAEIOU", "B" },
        { "B", "B" },
        { "D", "D" },
        { "F", "F" },
        { "J", "J" },
        { "K", "K" },
        { "M", "M" },
        { "V", "V" },
        { "BB", "BB" },
        { "BDFJKMV", "BDFJKMV" },
        { "KDÇA", "KDS" },
    };

    /// <summary>Spellings with an identical phonetic token.</summary>
    public static TheoryData<string, string> MatchingNameSpellings => new()
    {
        { "Cristofer", "KRSTF" },
        { "Cristopher", "KRSTF" },
        { "Christopher", "KRSTF" },
        { "Cristophr", "KRSTF" },
        { "Christofer", "KRSTF" },
        { "Christofr", "KRSTF" },
        { "Cristofr", "KRSTF" },
    };

    /// <summary>Common names and words with positional rules.</summary>
    public static TheoryData<string, string> PortugueseWords => new()
    {
        { "Casa", "KZ" },
        { "Caza", "KZ" },
        { "Cassa", "KS" },
        { "Açaí", "AS" },
        { "Maçã", "MS" },
        { "Pão", "P" },
        { "Queijo", "KJ" },
        { "Guitarra", "GT" },
        { "Machado", "MXD" },
        { "Chaves", "XVS" },
        { "Filho", "F" },
        { "Wellington", "VLNGTM" },
        { "William", "VLM" },
        { "Luís", "LS" },
        { "Luiz", "LS" },
    };

    /// <summary>Checks that both methods return the specified token.</summary>
    [Theory]
    [MemberData(nameof(CAndCedilla))]
    [MemberData(nameof(G))]
    [MemberData(nameof(H))]
    [MemberData(nameof(L))]
    [MemberData(nameof(N))]
    [MemberData(nameof(P))]
    [MemberData(nameof(T))]
    [MemberData(nameof(Q))]
    [MemberData(nameof(R))]
    [MemberData(nameof(S))]
    [MemberData(nameof(ScClusters))]
    [MemberData(nameof(W))]
    [MemberData(nameof(Y))]
    [MemberData(nameof(Z))]
    [MemberData(nameof(XAtWordBoundaries))]
    [MemberData(nameof(XAfterE))]
    [MemberData(nameof(XBeforeConsonants))]
    [MemberData(nameof(InteriorXAfterE))]
    [MemberData(nameof(XAfterVowelAndSofteningLetter))]
    [MemberData(nameof(XAfterVowelAndHardeningLetter))]
    [MemberData(nameof(OtherXContexts))]
    [MemberData(nameof(OverlappingXContexts))]
    [MemberData(nameof(VowelsAndUnchangedConsonants))]
    [MemberData(nameof(MatchingNameSpellings))]
    [MemberData(nameof(PortugueseWords))]
    public void ProducesExpectedToken(string word, string expected)
    {
        Assert.Equal(expected, Metaphone.Encode(word));
        Assert.True(Metaphone.TryEncode(word, out string? token));
        Assert.Equal(expected, token);
    }
}
