using System;

namespace Web.Core.Lsystems;

/// <summary>
/// Lindenmayer system (axiom + replacement rules), ported from the 2018
/// coursework Lab 2 (02-fractal-trees/Grammar.cs). Same semantics:
/// changing <see cref="Step"/> regenerates the turtle code.
/// </summary>
public sealed class Grammar
{
    public const string DefaultAxiom = "F";
    public const string DefaultRule = "F[+FF][-FF]F[-F][+F]F";
    public const string DefaultRuleX = "";
    public const string DefaultRuleY = "";
    public const double DefaultAngle = Math.PI / 5;
    public const int MaxSteps = 7;

    public Grammar(string axiom, string rule, string ruleX, string ruleY, double angle)
    {
        Axiom = axiom;
        Rule = rule;
        RuleX = ruleX;
        RuleY = ruleY;
        Angle = angle;
        Code = axiom;
    }

    public static Grammar CreateDefault() =>
        new(DefaultAxiom, DefaultRule, DefaultRuleX, DefaultRuleY, DefaultAngle);

    public string Axiom { get; }
    public string Rule { get; }
    public string RuleX { get; }
    public string RuleY { get; }
    public double Angle { get; }

    public int Step
    {
        get => step;
        set
        {
            if (value < 0 || value > MaxSteps)
                throw new ArgumentOutOfRangeException(nameof(value));

            step = value;
            Code = Expand(Axiom, step);
        }
    }

    private int step;

    public string Code { get; private set; }

    private string Expand(string axiom, int steps)
    {
        var code = axiom;
        for (var i = 0; i < steps; i++)
        {
            var sb = new System.Text.StringBuilder(code.Length * 3);
            foreach (var ch in code)
            {
                switch (ch)
                {
                    case 'F': sb.Append(Rule); break;
                    case 'X': sb.Append(RuleX); break;
                    case 'Y': sb.Append(RuleY); break;
                    default: sb.Append(ch); break;
                }
            }
            code = sb.ToString();
        }
        return code;
    }
}
