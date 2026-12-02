

Console.WriteLine("Введите название файла и его расшиерние: ");
string? file = Console.ReadLine();

if (string.IsNullOrWhiteSpace(file) || !File.Exists(file)){
    Console.WriteLine("Файл не найден.");
    return;
}
var lines = File.ReadAllLines(file);

int parsed = 0;
int unparsed = 0;

foreach (var line in lines)
{
    if (LogParser.TryParse(line, out var entry))
        parsed++;
    else unparsed++;
}
Console.WriteLine($"Всего строк: {lines.Length}");
Console.WriteLine($"Разобрано: {parsed}");
Console.WriteLine($"Не разобрано: {unparsed}");