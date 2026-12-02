using LogHound.Core;

Console.WriteLine("Введите название файла и его расширение:");
string? file = Console.ReadLine();

if (string.IsNullOrWhiteSpace(file) || !File.Exists(file)){
    Console.WriteLine("Файл не найден.");
    return 1;
}
int total = 0;
int parsed = 0;
int unparsed = 0;
try
{    
    foreach (var line in File.ReadLines(file))
    {
        total++;
        if (LogParser.TryParse(line, out var entry))
            parsed++;
        else unparsed++;
    }
}
catch (Exception){
    Console.WriteLine("Не удалось прочитать файл!");
    return 1;
}
Console.WriteLine($"Всего строк: {total}");
Console.WriteLine($"Разобрано: {parsed}");
Console.WriteLine($"Не разобрано: {unparsed}");
return 0;