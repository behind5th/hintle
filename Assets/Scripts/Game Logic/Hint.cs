using System;

[Serializable]
public class Hint
{
    public HintPresentation Classic;
    public HintPresentation Mathematical;
    public string[] Parameters;
    public int Order;
    public HintType Type;
    public bool IsFallback { get; set; }

    [NonSerialized]
    private Func<string, bool> condition;

    public Func<string, bool> Condition => condition;

    public Hint(HintPresentation classic, HintPresentation mathematical, string[] parameters, int order, HintType type, Func<string, bool> condition = null)
    {
        Classic = classic;
        Mathematical = mathematical;
        Parameters = parameters ?? Array.Empty<string>();
        Order = order;
        Type = type;
        this.condition = condition ?? throw new ArgumentNullException(nameof(condition));
    }
}

public enum HintType
{
    Sum, Subtraction, Product,
    Comparison, Parity, Statistics,
    Range, Multiple, Sniper,
    Prime, Other
}