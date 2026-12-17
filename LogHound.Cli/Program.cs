using LogHound.Core;
for (int i = 0; i < args.Length; i++)
{
    if(args[i] == "--codes")
    {
        string[] check_num = args[i+1].Split(',');
        for(int j = 0; j < check_num.Length; j++)
        {
            if(int.TryParse(check_num[j], out int num) == false)
            {
                Console.WriteLine("В параметр --codes было передано не числовое значение");
                return 1;
            }
        }
        
    }
    if(args[i] == "--threshold")
    {
        
            if(int.TryParse(args[i+1], out int num) == false)
            {
                Console.WriteLine("В параметр --threshold было передано не числовое значение");
                return 1;
            }
        
    }
    if(args[i] == "--window")
    {
        
            if(int.TryParse(args[i+1], out int num) == false)
            {
                Console.WriteLine("В параметр --window было передано не числовое значение");
                return 1;
            }
        
    }
    
}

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