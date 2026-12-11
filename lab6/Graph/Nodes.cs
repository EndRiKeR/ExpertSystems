using ExpertSystems.lab6.Logic;

namespace ExpertSystems.lab6.Graph;

// вершина графа: подцель, которую надо доказать
public class GoalNode
{
    public Atom Atom;   // атом подцели
    public string Text; // исходная запись атома, без подстановок
    public List<BranchNode> Branches = new List<BranchNode>(); // чем пробовали доказать; последняя ветка - текущая

    public GoalNode(Atom atom)
    {
        Atom = atom;
        Text = $"{atom.Name}({string.Join(", ", atom.Terms.Select(t => t.Name))})";
    }
}

// ветка графа: правило или факт, которым доказываем подцель
public class BranchNode
{
    public GoalNode Goal;       // подцель, которую доказываем
    public Rule? Rule;          // правило; null = подцель доказана фактом
    public string Title;        // номер правила или факт
    public string Substitution; // подстановка
    public List<GoalNode> In = new List<GoalNode>(); // входы правила - новые подцели

    public BranchNode(GoalNode goal, Rule? rule, string title, string substitution)
    {
        Goal = goal;
        Rule = rule;
        Title = title;
        Substitution = substitution;

        if (rule != null)
            In = rule.In.Select(atom => new GoalNode(atom)).ToList();
    }
}
