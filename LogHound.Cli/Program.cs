
const string file = "access.log";
var lines = File.ReadAllLines(file);

int parsed = 0;
int unparsed = 0;

foreach (var line in lines)
{
    if (LogParser.TryParse(line, out var entry))
        parsed++;
    else unparsed++;
        // Console.WriteLine($"{entry.Ip} {entry.Time:[dd.MM.yyyy HH:mm:ss zzz]} {entry.Method} {entry.Path} {entry.Status}\n"); на всякий 
}
Console.WriteLine($"Всего строк: {lines.Length}");
Console.WriteLine($"Разобрано: {parsed}");
Console.WriteLine($"Не разобрано: {unparsed}");