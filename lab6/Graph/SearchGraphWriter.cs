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

    // рендерит граф в PNG через Graphviz
    public static void RenderToPng(string pngPath, GoalNode root, bool hasAnswer)
    {
        var startInfo = new ProcessStartInfo("dot", $"-Tpng -o \"{pngPath}\"")
        {
            RedirectStandardInput = true,
            UseShellExecute = false,
            StandardInputEncoding = new UTF8Encoding(false),
        };

        using var process = Process.Start(startInfo)!;
        process.StandardInput.Write(ToDot(root, hasAnswer));
        process.StandardInput.Close();
        process.WaitForExit();
    }
}
