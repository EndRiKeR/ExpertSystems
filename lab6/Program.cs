using System.Text;
using ExpertSystems.lab6;
using ExpertSystems.lab6.Graph;
using ExpertSystems.lab6.Logic;

Console.OutputEncoding = Encoding.UTF8; // чтобы русский текст не превращался в кракозябры

var filePaths = args.Length > 0
    ? args
    : new[]
    {
        // @"C:\Work\Repos\ExpertSystems\lab6\Examples\penguin.txt",
        // @"C:\Work\Repos\ExpertSystems\lab6\Examples\return.txt",
        // @"C:\Work\Repos\ExpertSystems\lab6\Examples\noAnswer.txt",
        // @"C:\Work\Repos\ExpertSystems\lab6\Examples\lecture.txt"
        @"C:\Work\Repos\ExpertSystems\lab6\Examples\for_paper.txt"
    };

foreach (var filePath in filePaths)
{
    Console.WriteLine($"########## Файл: {filePath} ##########");
    Console.WriteLine();

    var ruleBase = RuleReader.ReadFromFile(filePath);

    Console.WriteLine("=== Обратный вывод: поиск в глубину от цели ===");
    Console.WriteLine();
    Console.WriteLine("Правила:");
    foreach (var rule in ruleBase.Rules)
        Console.WriteLine($"    R{rule.Num}: {rule}");
    Console.WriteLine($"Факты: {string.Join(", ", ruleBase.Facts)}");
    Console.WriteLine($"Цель:  {ruleBase.Goal}");

    Console.WriteLine();
    Console.WriteLine("--- Ход поиска ---");
    var goal = new GoalNode(ruleBase.Goal); // корень графа
    // кадры графа по шагам - в отдельную папку рядом с файлом задачи
    var framesDir = Path.Combine(Path.GetDirectoryName(filePath)!, Path.GetFileNameWithoutExtension(filePath) + "_steps");
    if (Directory.Exists(framesDir))
        Directory.Delete(framesDir, true); // старые кадры удаляем
    Directory.CreateDirectory(framesDir);

    var search = new BackwardSearch(ruleBase, goal, framesDir);
    search.Search();

    Console.WriteLine();
    Console.WriteLine("--- Итог ---");
    if (search.HasAnswer)
    {
        Console.WriteLine($"ЦЕЛЬ ДОКАЗАНА: {goal.Atom}");
        Console.WriteLine("Решение:");
        foreach (var branch in search.ClosedRules)
            Console.WriteLine($"    {branch.Title}: {branch.Rule}");
    }
    else
        Console.WriteLine("РЕШЕНИЯ НЕТ");

    SearchGraphWriter.RenderToPng(Path.ChangeExtension(filePath, ".png"), goal, search.HasAnswer);
    Console.WriteLine($"Кадры графа: {framesDir}");
    Console.WriteLine();
}
