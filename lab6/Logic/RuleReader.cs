namespace ExpertSystems.lab6.Logic;

// Формат файла (пустые строки и строки с # пропускаются):
//   число правил
//   правила, по одному в строке, например: M(x1) & O(N, x1) -> S(W, x1, N)
//   число фактов
//   факты, по одному в строке, например: O(N, M1)
//   цель, например: C(x0)
// Константы пишутся с большой буквы или с цифры, переменные - с маленькой буквы
// В каждом правиле должны быть свои имена переменных
public static class RuleReader
{
    public static RuleBase ReadFromFile(string filePath)
    {
        using var reader = new StreamReader(filePath);

        // 1. Правила
        var rules = new List<Rule>();
        var ruleCount = int.Parse(ReadLine(reader));
        for (var i = 0; i < ruleCount; i++)
            rules.Add(ParseRule(i + 1, ReadLine(reader)));

        // 2. Факты
        var facts = new List<Atom>();
        var factCount = int.Parse(ReadLine(reader));
        for (var i = 0; i < factCount; i++)
            facts.Add(ParseAtom(ReadLine(reader), new Dictionary<string, Term>()));

        // 3. Цель
        var goal = ParseAtom(ReadLine(reader), new Dictionary<string, Term>());

        return new RuleBase(rules, facts, goal);
    }

    private static Rule ParseRule(int num, string text)
    {
        var parts = text.Split("->");
        if (parts.Length != 2)
            throw new FormatException($"Правило задано неверно: \"{text}\".");

        var variables = new Dictionary<string, Term>(); // переменная с одним именем - один и тот же терм во всем правиле
        var input = parts[0].Split('&').Select(atom => ParseAtom(atom, variables)).ToList();
        return new Rule(num, input, ParseAtom(parts[1], variables));
    }

    private static Atom ParseAtom(string text, Dictionary<string, Term> variables)
    {
        var parts = text.Trim().TrimEnd(')').Split('('); // имя предиката и его аргументы
        if (parts.Length != 2)
            throw new FormatException($"Атом задан неверно: \"{text}\".");

        var atom = new Atom(parts[0].Trim());
        foreach (var name in parts[1].Split(',').Select(n => n.Trim()))
        {
            if (!variables.ContainsKey(name))
                variables[name] = new Term(name, !char.IsLower(name, 0)); // не с маленькой буквы - константа
            atom.Terms.Add(variables[name]);
        }

        return atom;
    }

    // читаем следующую непустую строку, комментарии (#) пропускаем
    private static string ReadLine(TextReader reader)
    {
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            var trimmed = line.Trim();
            if (trimmed.Length > 0 && !trimmed.StartsWith("#"))
                return trimmed;
        }

        throw new FormatException("В файле не хватает строк.");
    }
}
