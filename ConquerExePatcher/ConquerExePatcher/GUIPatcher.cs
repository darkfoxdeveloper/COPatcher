using System.Text;
using System.Text.RegularExpressions;

public static class GuiIniTextPatcher
{
    private static readonly Regex SectionHeader = new Regex(
        @"^\s*\[(?<name>[^\]]+)\]",
        RegexOptions.Compiled);

    private static readonly Regex KeyValueLine = new Regex(
        @"^(?<pre>\s*(?<key>[A-Za-z0-9_\-]+)\s*=\s*)(?<val>.*?)(?<post>\s*(?:[;#].*)?)$",
        RegexOptions.Compiled);

    public static void Apply(string iniPath)
    {
        var updates = new Dictionary<string, Dictionary<string, (string oldVal, string newVal)>>(StringComparer.OrdinalIgnoreCase)
        {
            ["0-3"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("610", "1060"), ["y"] = ("650", "965") },
            ["0-130"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("0", "448"), ["y"] = ("627", "939") },
            ["0-138"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("327", "775"), ["y"] = ("237", "365") },
            ["0-140"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("574", "880"), ["y"] = ("550", "855") },
            ["0-141"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("380", "815") },
            ["0-145"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("82", "530"), ["y"] = ("697", "1009") },
            ["0-148"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("117", "565"), ["y"] = ("404", "715") },
            ["0-158"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("365", "816"), ["y"] = ("300", "480") },
            ["0-174"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("254", "702"), ["y"] = ("452", "755") },
            ["0-191"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("734", "1030"), ["y"] = ("670", "980") },
            ["0-268"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("499", "931") },
            ["0-274"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("574", "880"), ["y"] = ("550", "865") },
            ["0-289"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("132", "580"), ["y"] = ("653", "965") },
            ["0-303"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("1000", "1390") },
            ["0-304"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("935", "1810") },
            ["0-325"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("165", "615"), ["y"] = ("639", "950") },
            ["0-328"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("223", "675"), ["y"] = ("654", "970") },
            ["0-339"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("276", "732"), ["y"] = ("650", "965") },
            ["0-357"] = new(StringComparer.OrdinalIgnoreCase) { ["y"] = ("315", "628") },
            ["0-360"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("574", "880"), ["y"] = ("550", "865") },
            ["0-367"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("574", "880"), ["y"] = ("520", "835") },
            ["0-371"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("680", "1130"), ["y"] = ("615", "940") },
            ["0-403"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("325", "780"), ["y"] = ("650", "965") },
            ["0-1198"] = new(StringComparer.OrdinalIgnoreCase) { ["y"] = ("283", "603") },
            ["0-1199"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("984", "1880") },
            ["0-1200"] = new(StringComparer.OrdinalIgnoreCase) { ["x"] = ("1004", "1900") },
        };

        byte[] bytes = File.ReadAllBytes(iniPath);

        string textLatin1 = Encoding.Latin1.GetString(bytes);
        string newline = textLatin1.Contains("\r\n") ? "\r\n" : "\n";

        var lines = SplitLinesKeepEmpty(textLatin1);

        string? currentSection = null;
        int changes = 0;

        for (int i = 0; i < lines.Count; i++)
        {
            var line = lines[i];

            var ms = SectionHeader.Match(line);
            if (ms.Success)
            {
                currentSection = ms.Groups["name"].Value.Trim();
                continue;
            }

            if (currentSection == null) continue;
            if (!updates.TryGetValue(currentSection, out var sectionUpdates)) continue;

            var mkv = KeyValueLine.Match(line);
            if (!mkv.Success) continue;

            var key = mkv.Groups["key"].Value.Trim();
            if (!sectionUpdates.TryGetValue(key, out var change)) continue;

            var val = mkv.Groups["val"].Value.Trim();
            if (!string.Equals(val, change.oldVal, StringComparison.Ordinal))
                continue;

            var pre = mkv.Groups["pre"].Value;
            var post = mkv.Groups["post"].Value;

            lines[i] = pre + change.newVal + post;
            changes++;
        }

        string outText = string.Join(newline, lines);
        byte[] outBytes = Encoding.Latin1.GetBytes(outText);

        File.WriteAllBytes(iniPath, outBytes);

        Console.WriteLine($"[GUI Patcher] Applied changes: {changes}");
    }

    private static List<string> SplitLinesKeepEmpty(string text)
    {
        var norm = text.Replace("\r\n", "\n").Replace("\r", "\n");
        return new List<string>(norm.Split('\n'));
    }
}
