using System.Globalization;
public static class LogParser
{
    public static bool TryParse(string line, out LogEntry entry)
    {
        entry = null!;
        var part = line.Split(' ');
        if (part.Length != 10) return false;
        if (!part[5].StartsWith('"') || !int.TryParse(part[8], out var status))return false;

        if (!DateTimeOffset.TryParseExact(
                $"{part[3]} {part[4]}",
                "'['dd/MMM/yyyy:HH:mm:ss zzz']'",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var time)){
            return false;
        }
        entry = new LogEntry
        {
            Ip = part[0],
            Time = time,
            Method = part[5].Trim('"'),
            Path = part[6],
            Status = status
        };
        return true;
    }
}