using System.Text;
using System.Text.RegularExpressions;

namespace backend.tests;

public enum CsvExpectedOutcome
{
    Success2xx,
    PreviewTruncated200,
    ValidationFailure400,
    Unauthorized401,
    Forbidden403,
    NotFound404,
    ConflictOrDuplicate409,
    Gone410,
    ServiceUnavailable5xx
}

public sealed record CsvRegisterCase(
    string CaseId,
    string Prefix,
    string FeatureGroup,
    int SequenceNumber,
    string TestName,
    string Steps,
    string TestData,
    string Expected,
    string ActorRole,
    CsvExpectedOutcome Outcome);

/// <summary>
/// Streaming RFC-4180 CSV loader reading 00-JamesThew-test-cases-master.csv directly
/// so xUnit [MemberData] executes every automatable CASE-ID 1-to-1.
/// </summary>
public static partial class CsvMasterRegisterLoader
{
    private static readonly Lazy<IReadOnlyDictionary<string, CsvRegisterCase>> CasesByIdLazy =
        new(LoadAllAutomatableCases, isThreadSafe: true);

    public static IReadOnlyDictionary<string, CsvRegisterCase> CasesById => CasesByIdLazy.Value;

    public static CsvRegisterCase Get(string caseId) => CasesById[caseId];

    public static IEnumerable<object[]> GetMemberDataForPrefixes(params string[] prefixes)
    {
        var allowed = new HashSet<string>(prefixes, StringComparer.OrdinalIgnoreCase);
        foreach (var item in CasesById.Values)
        {
            if (allowed.Contains(item.Prefix))
            {
                yield return [item.CaseId, item.FeatureGroup];
            }
        }
    }

    public static IEnumerable<object[]> GetMemberDataForFeatureGroups(params string[] featureGroups)
    {
        var allowed = new HashSet<string>(featureGroups, StringComparer.OrdinalIgnoreCase);
        foreach (var item in CasesById.Values)
        {
            if (allowed.Contains(item.FeatureGroup))
            {
                yield return [item.CaseId, item.FeatureGroup];
            }
        }
    }

    public static string ResolveMasterCsvPath()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "plans", "test-cases", "00-JamesThew-test-cases-master.csv");
            if (File.Exists(candidate))
            {
                return candidate;
            }
            dir = dir.Parent;
        }
        throw new FileNotFoundException("Could not locate plans/test-cases/00-JamesThew-test-cases-master.csv");
    }

    private static IReadOnlyDictionary<string, CsvRegisterCase> LoadAllAutomatableCases()
    {
        var path = ResolveMasterCsvPath();
        var text = File.ReadAllText(path, Encoding.UTF8);
        var rawRows = ParseCsvRecords(text);
        var dict = new Dictionary<string, CsvRegisterCase>(capacity: 12500, StringComparer.Ordinal);

        // Skip header row (index 0); 14 columns:
        // 1=ID, 2=Tên kiểm thử, 5=Các bước thực hiện, 6=Dữ liệu để kiểm thử, 7=Kết quả mong đợi
        for (var i = 1; i < rawRows.Count; i++)
        {
            var cols = rawRows[i];
            if (cols.Count < 8)
            {
                continue;
            }

            var caseId = cols[1].Trim();
            if (string.IsNullOrEmpty(caseId))
            {
                continue;
            }

            var parts = caseId.Split('-');
            if (parts.Length < 3)
            {
                continue;
            }

            var prefix = parts[0];
            var featureGroup = $"{parts[0]}-{parts[1]}";
            var seq = int.TryParse(parts[^1], out var n) ? n : i;
            var testName = cols[2];
            var steps = cols[5];
            var testData = cols[6];
            var expected = cols[7];

            if (IsBlockedExternalInfraOrDevice(featureGroup, testName, testData, steps))
            {
                continue;
            }

            var actor = ParseActorRole(testName, testData);
            var outcome = ParseExpectedOutcome(testName, testData, expected);

            dict[caseId] = new CsvRegisterCase(
                caseId,
                prefix,
                featureGroup,
                seq,
                testName,
                steps,
                testData,
                expected,
                actor,
                outcome);
        }

        return dict;
    }

    public static bool IsBlockedExternalInfraOrDevice(string featureGroup, string testName, string testData, string steps)
    {
        var combined = $"{testName} {testData} {steps}";
        if (InfraLoadOrChaosRegex().IsMatch(combined))
        {
            return true;
        }

        if (featureGroup is "NFR-COMPAT" or "NFR-A11Y" && CrossPlatformDeviceRegex().IsMatch(combined))
        {
            return true;
        }

        return false;
    }

    private static string ParseActorRole(string testName, string testData)
    {
        var src = $"{testName} {testData}";
        if (src.Contains("ADMIN", StringComparison.OrdinalIgnoreCase) || src.Contains("Quản trị", StringComparison.OrdinalIgnoreCase))
        {
            return "ADMIN";
        }
        if (src.Contains("CHEF", StringComparison.OrdinalIgnoreCase))
        {
            return "CHEF";
        }
        if (src.Contains("expired", StringComparison.OrdinalIgnoreCase) ||
            src.Contains("hết hạn", StringComparison.OrdinalIgnoreCase) ||
            src.Contains("subscriptionActive=false", StringComparison.OrdinalIgnoreCase))
        {
            return "MEMBER_EXPIRED";
        }
        if (src.Contains("MEMBER", StringComparison.OrdinalIgnoreCase) ||
            src.Contains("Hội viên", StringComparison.OrdinalIgnoreCase) ||
            src.Contains("VIP", StringComparison.OrdinalIgnoreCase))
        {
            return "MEMBER_ACTIVE";
        }
        return "GUEST";
    }

    private static CsvExpectedOutcome ParseExpectedOutcome(string testName, string testData, string expected)
    {
        if (expected.Contains("410", StringComparison.Ordinal))
        {
            return CsvExpectedOutcome.Gone410;
        }
        if (Status401Regex().IsMatch(expected))
        {
            return CsvExpectedOutcome.Unauthorized401;
        }
        if (Status403Regex().IsMatch(expected) || expected.Contains("SUBSCRIPTION_EXPIRED", StringComparison.OrdinalIgnoreCase))
        {
            return CsvExpectedOutcome.Forbidden403;
        }
        if (Status404Regex().IsMatch(expected))
        {
            return CsvExpectedOutcome.NotFound404;
        }
        if (Status409Regex().IsMatch(expected) || expected.Contains("already voted", StringComparison.OrdinalIgnoreCase))
        {
            return CsvExpectedOutcome.ConflictOrDuplicate409;
        }
        if (Status5xxRegex().IsMatch(expected))
        {
            return CsvExpectedOutcome.ServiceUnavailable5xx;
        }
        if (Status400Regex().IsMatch(expected) ||
            expected.Contains("JsonException", StringComparison.OrdinalIgnoreCase) ||
            expected.Contains("InvalidOperationException", StringComparison.OrdinalIgnoreCase))
        {
            return CsvExpectedOutcome.ValidationFailure400;
        }
        if (expected.Contains("PREVIEW", StringComparison.Ordinal) ||
            expected.Contains("30%", StringComparison.Ordinal) ||
            expected.Contains("IsContentTruncated", StringComparison.OrdinalIgnoreCase))
        {
            return CsvExpectedOutcome.PreviewTruncated200;
        }
        return CsvExpectedOutcome.Success2xx;
    }

    private static List<List<string>> ParseCsvRecords(string content)
    {
        var records = new List<List<string>>(12600);
        var currentRecord = new List<string>(14);
        var currentField = new StringBuilder(256);
        var inQuotes = false;
        var startIndex = content.Length > 0 && content[0] == '\uFEFF' ? 1 : 0;

        for (var i = startIndex; i < content.Length; i++)
        {
            var ch = content[i];
            if (inQuotes)
            {
                if (ch == '"')
                {
                    if (i + 1 < content.Length && content[i + 1] == '"')
                    {
                        currentField.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    currentField.Append(ch);
                }
            }
            else
            {
                if (ch == '"')
                {
                    inQuotes = true;
                }
                else if (ch == ',')
                {
                    currentRecord.Add(currentField.ToString());
                    currentField.Clear();
                }
                else if (ch is '\r' or '\n')
                {
                    if (ch == '\r' && i + 1 < content.Length && content[i + 1] == '\n')
                    {
                        i++;
                    }
                    currentRecord.Add(currentField.ToString());
                    currentField.Clear();
                    if (currentRecord.Count > 1 || (currentRecord.Count == 1 && currentRecord[0].Length > 0))
                    {
                        records.Add(currentRecord);
                    }
                    currentRecord = new List<string>(14);
                }
                else
                {
                    currentField.Append(ch);
                }
            }
        }

        if (currentField.Length > 0 || currentRecord.Count > 0)
        {
            currentRecord.Add(currentField.ToString());
            records.Add(currentRecord);
        }

        return records;
    }

    [GeneratedRegex(@"\bk6\b|soak\s*test|4\s*giờ|\b\d{2,4}\s*vu\b|docker\s+stats|docker\s+(?:stop|kill|pause|restart)|container\s+(?:sqlserver|rabbitmq|redis)\s+bị\s+dừng|ngắt\s+kết\s+nối\s+tcp\s+tới\s+sql\s+server|tắt\s+container", RegexOptions.IgnoreCase)]
    private static partial Regex InfraLoadOrChaosRegex();

    [GeneratedRegex(@"\bsafari\b|\bios\b|\biphone\b|\bipad\b|\bmacos\b|\bvoiceover\b|\bnvda\b|\bfirefox\b|webkit", RegexOptions.IgnoreCase)]
    private static partial Regex CrossPlatformDeviceRegex();

    [GeneratedRegex(@"HTTP\s*401|\b401\s+Unauthorized|Xác nhận HTTP 401|trả\s+401\b", RegexOptions.IgnoreCase)]
    private static partial Regex Status401Regex();

    [GeneratedRegex(@"HTTP\s*403|\b403\s+Forbidden|Xác nhận HTTP 403|trả\s+403\b", RegexOptions.IgnoreCase)]
    private static partial Regex Status403Regex();

    [GeneratedRegex(@"HTTP\s*404|\b404\s+Not\s+Found|Xác nhận HTTP 404|trả\s+404\b", RegexOptions.IgnoreCase)]
    private static partial Regex Status404Regex();

    [GeneratedRegex(@"HTTP\s*409|\b409\s+Conflict|Xác nhận HTTP 409|trả\s+409\b", RegexOptions.IgnoreCase)]
    private static partial Regex Status409Regex();

    [GeneratedRegex(@"HTTP\s*4(?:00|13|15|22|29)|\b4(?:00|22)\s+(?:Bad\s+Request|Unprocessable)|Xác nhận HTTP 4(?:00|22)|trả\s+400\b", RegexOptions.IgnoreCase)]
    private static partial Regex Status400Regex();

    [GeneratedRegex(@"HTTP\s*50[0234]|\b50[0234]\s+(?:Internal|Bad\s+Gateway|Service\s+Unavailable|Gateway\s+Timeout)|Xác nhận HTTP 50[0234]", RegexOptions.IgnoreCase)]
    private static partial Regex Status5xxRegex();
}
