namespace LogHound.Generator;

using Bogus;

using LogHound.Core;

public static class Generator
{
    static readonly string[] Methods =
    [
        "GET", "POST"
    ];
    static readonly string[] Paths =
    [
        "/login", "/admin", "/index.html"
    ];
    public static string GenerateLogString(LogEntry e)
    => GenerateLogString(e.Ip, e.Time, e.Method, e.Path, e.Status, 512);
    public static string GenerateLogString(LogEntry e, int length)
    => GenerateLogString(e.Ip, e.Time, e.Method, e.Path, e.Status, length);
    public static string GenerateLogString(string ip, DateTimeOffset time, string method, string path, int status)
    => GenerateLogString(ip, time, method, path, status, 512);
    public static string GenerateLogString(string ip, DateTimeOffset time, string method, string path, int status, int length)
    {
        return $"{ip}\t - - [{time:dd/MMM/yyyy:HH:mm:ss +0300}] \"{method} {path} HTTP/1.1\" {status} {length}";
    }
    public static void WriteLogEntriesToFile(string path, LogEntry[] logEntries)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        for (int i = 0; i < logEntries.Length; i++)
        {
            File.AppendAllText(path, $"{GenerateLogString(logEntries[i])}\n");
        }
    }
    public static LogEntry[] GenerateLogEntries(int count, int? seed = null)
    {

        Randomizer random = new Randomizer(seed ?? Random.Shared.Next());
        Faker faker = new Faker
        {
            Random = random
        };

        List<string> ipPool = [];
        for (int i = 0; i < faker.Random.Int(20, 29); i++)
        {
            ipPool.Add(faker.Internet.Ip().ToString());
        }

        var currentTime = DateTimeOffset.Now.AddMinutes(-count);
        var timeStep = TimeSpan.FromSeconds(1);

        var attackerIp = faker.PickRandom(ipPool);
        var attackCount = faker.Random.Int(8, 12);
        var attackAt = faker.Random.Int(0, count - 1);

        var logEntries = new List<LogEntry>(count + attackCount + 10);

        for (int i = 0; i < count; i++)
        {
            int status = faker.Random.Int(1, 100) switch
            {
                <= 80 => 200,
                <= 90 => 401,
                _ => 404
            };

            if (i == attackAt)
            {
                for (int j = 0; j < attackCount; j++)
                {
                    currentTime = currentTime.Add(TimeSpan.FromSeconds(0.5));
                    logEntries.Add(new LogEntry
                    {
                        Ip = attackerIp,
                        Time = currentTime,
                        Method = faker.PickRandom(Methods),
                        Path = faker.PickRandom(Paths),
                        Status = 401
                    });
                }
            }
            currentTime = currentTime.Add(timeStep);
            logEntries.Add(new LogEntry
            {
                Ip = faker.PickRandom(ipPool),
                Time = currentTime,
                Method = faker.PickRandom(Methods),
                Path = faker.PickRandom(Paths),
                Status = status
            });

        }
        return logEntries.ToArray();
    }
    public static void Generate(string path, int count, int? seed = null)
    {
        LogEntry[] logEntries = GenerateLogEntries(count, seed);
        WriteLogEntriesToFile(path, logEntries);
    }
}