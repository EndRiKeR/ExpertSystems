namespace ExpertSystems.lab6.Logic;

// атом (предикат): имя и аргументы
public class Atom
{
    public string Name;                         // имя предиката
    public List<Term> Terms = new List<Term>(); // аргументы предиката

    public Atom(string name)
    {
        Name = name;
    }

    public override string ToString()
    {
        return $"{Name}({string.Join(", ", Terms)})";
    }
}
