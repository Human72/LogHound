using System.Globalization;
using System.Net;
namespace LogHound.Core
{    
    public static class LogParser
    {
        public static bool TryParse(string line, out LogEntry entry)
        {
            entry = null!;
            var part = line.Split(' ');
            if(!IPAddress.TryParse(part[0], out _)) return false;
            if (part.Length != 10) return false;
            if (!part[5].StartsWith('"') || !part[7].EndsWith('"'))return false;
            if(part[1] != "-" || part[2] != "-")return false;
            if(!int.TryParse(part[8], out var status)) return false;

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
}