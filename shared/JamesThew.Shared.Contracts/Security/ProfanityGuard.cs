using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace JamesThew.Shared.Contracts.Security;

/// <summary>
/// Bilingual (Vietnamese &amp; English) profanity and vulgarity detector with culinary false-positive protection.
/// </summary>
public static partial class ProfanityGuard
{
    public const string DefaultViolationMessage =
        "Your submission contains inappropriate or offensive language. Please use respectful wording.";

    // Exact whole-word tokens matched BEFORE stripping Vietnamese diacritics
    // (avoids false positives on culinary words such as "lon", "bưởi", "đu đủ", "các").
    private static readonly HashSet<string> AccentedBannedTokens = new(StringComparer.Ordinal)
    {
        "địt", "lồn", "buồi", "cặc", "đéo", "đĩ", "đụ",
        "đm", "đkm", "đcm", "đmm", "dm", "dkm", "dcm", "dmm",
        "vcl", "vl", "vkl", "clgt",
        "fuck", "fucking", "fucker", "motherfucker", "fck", "fuk",
        "shit", "bullshit", "bitch", "bitches", "asshole", "bastard",
        "dickhead", "cunt", "whore", "slut", "stfu", "wtf"
    };

    private static readonly string[] AccentedBannedPhrases =
    [
        "địt mẹ", "địt con mẹ", "đụ má", "đụ mẹ", "cái lồn", "con lồn",
        "vãi lồn", "mặt lồn", "hãm lồn", "xạo lồn", "web lồn",
        "con cặc", "cái cặc", "đầu buồi", "đéo mẹ", "chó đẻ", "óc chó", "khốn nạn"
    ];

    // Multi-word phrases matched AFTER stripping diacritics so unaccented bypasses
    // (e.g. "dit me web lon", "con cac", "dau buoi") are blocked without flagging "1 lon sua" or "che buoi".
    private static readonly string[] UnaccentedBannedPhrases =
    [
        "dit me", "dit con me", "dit ma", "dit cu", "dit cha",
        "du ma", "du me", "du con me",
        "con cac", "cai cac", "dau buoi", "con buoi", "cai buoi",
        "cai lon", "vai lon", "mat lon", "ham lon", "xao lon", "nung lon", "web lon", "do lon", "nhu lon",
        "deo me", "oc cho", "cho de", "khon nan",
        "f u c k", "s h i t", "b i t c h", "d i t", "l o n"
    ];

    public static bool ContainsProfanity(params string?[] fields)
    {
        foreach (var field in fields)
        {
            if (IsTextProfane(field))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsTextProfane(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        var normalized = raw.Normalize(NormalizationForm.FormC).ToLowerInvariant();
        normalized = CollapseSeparatedSingleLetters(normalized);
        normalized = CollapseLeetspeak(normalized);

        var tokens = ExtractWordTokens(normalized);
        foreach (var token in tokens)
        {
            if (AccentedBannedTokens.Contains(token))
            {
                return true;
            }
        }

        var joinedAccented = $" {string.Join(' ', tokens)} ";
        foreach (var phrase in AccentedBannedPhrases)
        {
            if (joinedAccented.Contains($" {phrase} ", StringComparison.Ordinal))
            {
                return true;
            }
        }

        var strippedJoined = $" {StripDiacritics(string.Join(' ', tokens))} ";
        foreach (var phrase in UnaccentedBannedPhrases)
        {
            if (strippedJoined.Contains($" {phrase} ", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static string CollapseSeparatedSingleLetters(string input) =>
        ObfuscatedChainRegex().Replace(input, static match => SeparatorCharsRegex().Replace(match.Value, string.Empty));

    private static string CollapseLeetspeak(string input) =>
        input.Replace("f*ck", "fuck", StringComparison.Ordinal)
             .Replace("sh*t", "shit", StringComparison.Ordinal)
             .Replace("b*tch", "bitch", StringComparison.Ordinal)
             .Replace("đ*t", "địt", StringComparison.Ordinal)
             .Replace("l*n", "lồn", StringComparison.Ordinal);

    private static List<string> ExtractWordTokens(string input)
    {
        var matches = WordTokenRegex().Matches(input);
        var list = new List<string>(matches.Count);
        foreach (Match match in matches)
        {
            if (match.Success && match.Value.Length > 0)
            {
                list.Add(match.Value);
            }
        }

        return list;
    }

    private static string StripDiacritics(string text)
    {
        var decomposed = text.Replace('đ', 'd').Replace('Đ', 'd').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    [GeneratedRegex(@"(?<![\p{L}\p{N}])\p{L}(?:[._\-*]+\p{L})+(?![\p{L}\p{N}])")]
    private static partial Regex ObfuscatedChainRegex();

    [GeneratedRegex(@"[._\-*]+")]
    private static partial Regex SeparatorCharsRegex();

    [GeneratedRegex(@"[\p{L}\p{N}]+")]
    private static partial Regex WordTokenRegex();
}
