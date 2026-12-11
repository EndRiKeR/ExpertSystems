namespace ExpertSystems.lab6.Logic;

public class RuleBase
{
    public List<Rule> Rules { get; } // база правил
    public List<Atom> Facts { get; } // факты - атомы, в которых стоят только константы
    public Atom Goal { get; }        // целевой атом, может содержать переменные

    public RuleBase(List<Rule> rules, List<Atom> facts, Atom goal)
    {
        Rules = rules;
        Facts = facts;
        Goal = goal;
    }
}
