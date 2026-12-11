namespace ExpertSystems.lab6.Logic;

public class Rule
{
    public int Num;       // номер правила
    public List<Atom> In; // входные атомы
    public Atom Out;      // выходной атом

    public Rule(int num, List<Atom> input, Atom output)
    {
        Num = num;
        In = input;
        Out = output;
    }

    // копия правила со своими переменными: унификация меняет термы, а исходное правило портить нельзя
    public Rule Copy()
    {
        var terms = new Dictionary<Term, Term>(); // старый терм -> его копия (одна на все правило)
        return new Rule(Num, In.Select(atom => CopyAtom(atom, terms)).ToList(), CopyAtom(Out, terms));
    }

    private static Atom CopyAtom(Atom atom, Dictionary<Term, Term> terms)
    {
        var copy = new Atom(atom.Name);
        foreach (var term in atom.Terms)
        {
            if (!terms.ContainsKey(term))
                terms[term] = new Term(term.Name, term.IsConstant);
            copy.Terms.Add(terms[term]);
        }

        return copy;
    }

    public override string ToString()
    {
        return $"{string.Join(" & ", In)} -> {Out}";
    }
}
