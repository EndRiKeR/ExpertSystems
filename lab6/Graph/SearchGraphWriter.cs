using System.Diagnostics;
using System.Text;

namespace ExpertSystems.lab6.Graph;

// рисует граф поиска: овалы - подцели, прямоугольники - правила и факты, красным выделено решение
public static class SearchGraphWriter
{
    private static string ToDot(GoalNode root, bool hasAnswer)
    {
        var sb = new StringBuilder();
        sb.AppendLine("digraph G {");
        sb.AppendLine("    node [fontname=\"Arial\"];");
        sb.AppendLine("    edge [fontname=\"Arial\", fontsize=11];");

        var count = 0;
        AddGoal(sb, root, hasAnswer, ref count);

        sb.AppendLine("}");
        return sb.ToString();
    }

    // добавляет подцель и все, что под ней; возвращает имя вершины
    private static string AddGoal(StringBuilder sb, GoalNode goal, bool inSolution, ref int count)
    {
        var id = $"n{count++}";
        sb.AppendLine($"    {id} [label=\"{goal.Text}\", {Style(inSolution)}];");

        foreach (var branch in goal.Branches)
        {
            var branchId = $"n{count++}";
            var branchInSolution = inSolution && branch == goal.Branches.Last(); // остальные ветки отменены возвратом
            var style = Style(branchInSolution);

            sb.AppendLine($"    {branchId} [shape=box, label=\"{branch.Title}\", {style}];");
            sb.AppendLine($"    {id} -> {branchId} [label=\" {branch.Substitution}\", {style}];");

            foreach (var input in branch.In)
            {
                var inputId = AddGoal(sb, input, branchInSolution, ref count);
                sb.AppendLine($"    {branchId} -> {inputId} [{style}];");
            }
        }

        return id;
    }

    private static string Style(bool inSolution)
    {
        return inSolution ? "color=red, penwidth=2" : "color=gray, fontcolor=gray40, style=dashed";
    }

    // ---------- КАДР ОДНОГО ШАГА ----------
    // голова SOW - желтая, открытые вершины - белые, закрытые (доказанные) - зеленые,
    // открытые правила - синие, закрытые правила и факты - зеленые, отмененное возвратом - серое пунктиром

    private static string ToStepDot(GoalNode root, IReadOnlyCollection<GoalNode> openGoals,
        IReadOnlyCollection<BranchNode> openRules, string title, IEnumerable<string> stacks)
    {
        var sb = new StringBuilder();
        sb.AppendLine("digraph G {");
        sb.AppendLine("    node [fontname=\"Arial\"];");
        sb.AppendLine("    edge [fontname=\"Arial\", fontsize=11];");
        sb.AppendLine("    labelloc=t; labeljust=l; fontname=\"Arial\";");
        var caption = Escape(title) + "\\l\\l" + string.Join("", stacks.Select(s => Escape(s) + "\\l"));
        sb.AppendLine($"    label=\"{caption}\";");

        var count = 0;
        AddStepGoal(sb, root, true, openGoals, openRules, ref count);

        sb.AppendLine("}");
        return sb.ToString();
    }

    private static string AddStepGoal(StringBuilder sb, GoalNode goal, bool active,
        IReadOnlyCollection<GoalNode> openGoals, IReadOnlyCollection<BranchNode> openRules, ref int count)
    {
        var id = $"n{count++}";
        var isOpen = openGoals.Contains(goal);

        // текущая ветка вершины - последняя, если правило еще открыто или вершина уже доказана
        var last = goal.Branches.LastOrDefault();
        BranchNode? current = null;
        if (active && last != null && (!isOpen || openRules.Contains(last)))
            current = last;

        // исходная запись и, если подстановка ее изменила, текущий вид атома
        var now = goal.Atom.ToString();
        var label = now == goal.Text ? goal.Text : $"{goal.Text}\\n{now}";

        string style;
        if (!active)
            style = Gray;
        else if (openGoals.Count > 0 && openGoals.First() == goal)
            style = "style=filled, fillcolor=gold, penwidth=2";       // голова SOW
        else if (isOpen)
            style = "style=filled, fillcolor=white";                  // в SOW
        else
            style = "style=filled, fillcolor=palegreen, color=darkgreen"; // в SZW

        sb.AppendLine($"    {id} [label=\"{label}\", {style}];");

        foreach (var branch in goal.Branches)
        {
            var branchId = $"n{count++}";
            var branchActive = branch == current;

            string branchStyle;
            if (!branchActive)
                branchStyle = Gray;
            else if (openRules.Contains(branch))
                branchStyle = "color=blue, fontcolor=blue, penwidth=2";       // в SOR
            else
                branchStyle = "color=darkgreen, fontcolor=darkgreen, penwidth=2"; // в SZR или факт

            sb.AppendLine($"    {branchId} [shape=box, label=\"{branch.Title}\", {branchStyle}];");
            sb.AppendLine($"    {id} -> {branchId} [label=\" {branch.Substitution}\", {branchStyle}];");

            foreach (var input in branch.In)
            {
                var inputId = AddStepGoal(sb, input, branchActive, openGoals, openRules, ref count);
                sb.AppendLine($"    {branchId} -> {inputId} [{(branchActive ? "" : Gray)}];");
            }
        }

        return id;
    }

    private const string Gray = "color=gray, fontcolor=gray50, style=dashed";

    private static string Escape(string text) => text.Replace("\"", "\\\"");

    public static void RenderStepToPng(string pngPath, GoalNode root, IEnumerable<GoalNode> openGoals,
        IEnumerable<BranchNode> openRules, string title, IEnumerable<string> stacks)
    {
        Render(pngPath, ToStepDot(root, openGoals.ToList(), openRules.ToList(), title, stacks));
    }

    // рендерит граф в PNG через Graphviz
    public static void RenderToPng(string pngPath, GoalNode root, bool hasAnswer)
    {
        Render(pngPath, ToDot(root, hasAnswer));
    }

    private static void Render(string pngPath, string dot)
    {
        var startInfo = new ProcessStartInfo("dot", $"-Tpng -o \"{pngPath}\"")
        {
            RedirectStandardInput = true,
            UseShellExecute = false,
            StandardInputEncoding = new UTF8Encoding(false),
        };

        using var process = Process.Start(startInfo)!;
        process.StandardInput.Write(dot);
        process.StandardInput.Close();
        process.WaitForExit();
    }
}
