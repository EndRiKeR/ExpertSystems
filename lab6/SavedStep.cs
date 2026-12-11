using ExpertSystems.lab6.Graph;
using ExpertSystems.lab6.Logic;

namespace ExpertSystems.lab6;

// состояние поиска перед шагом, чтобы к нему можно было вернуться
public class SavedStep
{
    public int Next;            // с какого варианта продолжить перебор
    public List<Term> Changed;  // переменные, которые изменились на этом шаге

    // копии стеков и списков
    public Stack<GoalNode> OpenGoals;
    public Stack<BranchNode> OpenRules;
    public List<BranchNode> ClosedRules;
    public List<Atom> Facts;

    public SavedStep(int next, List<Term> changed, Stack<GoalNode> openGoals, Stack<BranchNode> openRules,
        List<BranchNode> closedRules, List<Atom> facts)
    {
        Next = next;
        Changed = changed;
        OpenGoals = new Stack<GoalNode>(openGoals.Reverse()); // без Reverse копия стека будет перевернутой
        OpenRules = new Stack<BranchNode>(openRules.Reverse());
        ClosedRules = closedRules.ToList();
        Facts = facts.ToList();
    }
}
