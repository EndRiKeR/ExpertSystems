using ExpertSystems.lab6.Graph;
using ExpertSystems.lab6.Logic;

namespace ExpertSystems.lab6;

// обратный вывод: поиск в глубину от цели с унификацией переменных
public class BackwardSearch
{
    private List<Rule> _rules;             // база правил
    private List<Atom> _facts;             // список закрытых вершин: заданные факты и все, что доказали

    private Stack<GoalNode> _openGoals;    // стек открытых вершин (подцелей)
    private Stack<BranchNode> _openRules;  // стек открытых правил
    private List<BranchNode> _closedRules; // список доказанных правил

    private Stack<SavedStep> _history;     // состояния перед каждым шагом, для возврата

    private bool _hasAnswer = false;    // true = решение есть; false = пока неизвестно
    private bool _hasNoAnswer = false;  // true = решения нет; false = пока неизвестно

    private int _step; // номер шага, для лога

    private GoalNode _root;        // корень графа, для кадров
    private string? _framesDir;    // папка для кадров графа; null = кадры не рисуем

    public bool HasAnswer => _hasAnswer;
    public IReadOnlyList<BranchNode> ClosedRules => _closedRules;

    public BackwardSearch(RuleBase ruleBase, GoalNode goal, string? framesDir = null)
    {
        _root        = goal;
        _framesDir   = framesDir;
        _rules       = ruleBase.Rules;
        _facts       = ruleBase.Facts.ToList();
        _openGoals   = new Stack<GoalNode>();
        _openRules   = new Stack<BranchNode>();
        _closedRules = new List<BranchNode>();
        _history     = new Stack<SavedStep>();

        _openGoals.Push(goal); // цель - первая подцель
    }

    // метод поиска
    public void Search()
    {
        LogStacks("Начальное состояние");

        while (!_hasAnswer && !_hasNoAnswer) // пока неизвестно, есть ли решение...
        {
            _step++;
            Console.WriteLine();
            var title = $"Шаг {_step}. Подцель {_openGoals.Peek().Atom}";
            Console.WriteLine(title);

            if (!Descendants(0)) // если подцель доказать нечем...
                Backtracking();  // ...откатываемся назад и ищем другой путь

            LogStacks(title);
        }
    }

    // метод потомков: ищем факт или правило для подцели из головы стека, начиная с варианта start
    private bool Descendants(int start)
    {
        var goal = _openGoals.Peek();

        for (var i = start; i < _facts.Count + _rules.Count; i++) // сначала перебираем факты, потом правила
        {
            var rule = i < _facts.Count ? null : _rules[i - _facts.Count].Copy();
            var atom = rule == null ? _facts[i] : rule.Out;
            var title = rule == null ? $"факт {atom}" : $"R{rule.Num}";

            if (atom.Name != goal.Atom.Name) // предикаты разные - пропуск
                continue;

            if (_openRules.Any(r => r.Title == title)) // правило уже открыто - пропуск, иначе зациклимся
                continue;

            var changed = new List<Term>(); // переменные, которые изменит унификация
            if (!Unify(goal.Atom, atom, changed))
            {
                Free(changed);
                Log($"{title}: унификация невозможна");
                continue;
            }

            _history.Push(new SavedStep(i + 1, changed, _openGoals, _openRules, _closedRules, _facts));

            var substitution = string.Join(", ", changed.Select(t => $"{t.Name}/{t.Value ?? t.Link!.Name}"));
            Log($"{title}: унификация успешна, подстановка {{{substitution}}}");

            var branch = new BranchNode(goal, rule, title, substitution);
            goal.Branches.Add(branch);

            if (rule == null) // нашли факт - подцель доказана
            {
                _openGoals.Pop();
                Marking();
            }
            else // нашли правило - его входы становятся новыми подцелями
            {
                _openRules.Push(branch);
                foreach (var input in Enumerable.Reverse(branch.In)) // первый вход окажется в голове стека
                    _openGoals.Push(input);
            }

            return true;
        }

        return false;
    }

    // метод разметки: поднимаемся снизу вверх и закрываем доказанные правила
    private void Marking()
    {
        // если в голове стека снова выход открытого правила, то все его входы уже доказаны
        while (_openRules.Count > 0 && _openGoals.Peek() == _openRules.Peek().Goal)
        {
            var rule = _openRules.Pop();
            var goal = _openGoals.Pop();
            _closedRules.Add(rule);
            _facts.Add(goal.Atom); // выход правила становится новым фактом
            Log($"Разметка: {rule.Title} доказано => новый факт {goal.Atom}");
        }

        if (_openGoals.Count == 0) // подцелей не осталось - цель доказана
            _hasAnswer = true;
    }

    // метод возврата: отменяем шаги, пока не найдем подцель, которую можно доказать по-другому
    private void Backtracking()
    {
        Log($"Подцель {_openGoals.Peek().Atom} доказать нечем => возврат");

        while (_history.Count > 0)
        {
            var saved = _history.Pop();
            Free(saved.Changed);
            _openGoals   = saved.OpenGoals;
            _openRules   = saved.OpenRules;
            _closedRules = saved.ClosedRules;
            _facts       = saved.Facts;
            Log($"Возврат к подцели {_openGoals.Peek().Atom}");

            if (Descendants(saved.Next))
                return;
        }

        _hasNoAnswer = true; // отменили все шаги - решения нет
    }

    // унификация термов, стоящих на одинаковых местах; возвращает false, если она невозможна
    private bool Unify(Atom first, Atom second, List<Term> changed)
    {
        if (first.Terms.Count != second.Terms.Count)
            return false;

        for (var i = 0; i < first.Terms.Count; i++)
        {
            // если переменная уже связана - берем то, с чем она связана
            var term1 = first.Terms[i].End();
            var term2 = second.Terms[i].End();

            if (term1 == term2) // это одна и та же переменная
                continue;

            // 1. оба терма имеют значение: они должны совпасть
            if (term1.Flag == TermFlag.Valued && term2.Flag == TermFlag.Valued)
            {
                if (term1.Value != term2.Value)
                    return false;
            }
            // 2. один терм - переменная, другой имеет значение: переменная получает это значение
            else if (term2.Flag == TermFlag.Valued)
            {
                term1.Flag = TermFlag.Valued;
                term1.Value = term2.Value;
                changed.Add(term1);
            }
            else if (term1.Flag == TermFlag.Valued)
            {
                term2.Flag = TermFlag.Valued;
                term2.Value = term1.Value;
                changed.Add(term2);
            }
            // 3. оба терма - переменные: они становятся связанными
            else
            {
                term2.Flag = TermFlag.Linked;
                term2.Link = term1;
                changed.Add(term2);
            }
        }

        return true;
    }

    // отменяем подстановку: переменные снова свободны
    private void Free(List<Term> terms)
    {
        foreach (var term in terms)
        {
            term.Flag = TermFlag.Free;
            term.Value = null;
            term.Link = null;
        }
    }

    // ---------- ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ДЛЯ ВЫВОДА ----------

    private void Log(string message)
    {
        Console.WriteLine($"    {message}");
    }

    // SOW - стек открытых вершин, SOR - стек открытых правил (голова слева)
    // SZW - закрытые вершины (факты и доказанное), SZR - закрытые правила (в порядке закрытия)
    private void LogStacks(string title)
    {
        var lines = new List<string>
        {
            $"SOW: [{string.Join(", ", _openGoals.Select(g => g.Atom))}]",
            $"SOR: [{string.Join(", ", _openRules.Select(r => r.Title))}]",
            $"SZW: [{string.Join(", ", _facts)}]",
            $"SZR: [{string.Join(", ", _closedRules.Select(r => r.Title))}]",
        };

        foreach (var line in lines)
            Log(line);

        if (_framesDir != null) // кадр графа с текущим состоянием
        {
            var path = Path.Combine(_framesDir, $"step_{_step:D2}.png");
            SearchGraphWriter.RenderStepToPng(path, _root, _openGoals, _openRules, title, lines);
        }
    }
}
