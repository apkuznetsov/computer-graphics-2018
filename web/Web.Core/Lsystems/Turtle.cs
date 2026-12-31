using System;
using System.Collections.Generic;

namespace Web.Core.Lsystems;

public readonly record struct Segment(double X1, double Y1, double X2, double Y2);

/// <summary>
/// Turtle interpreter for the L-system code, ported from the 2018
/// coursework Lab 2 (02-fractal-trees/Turtle.cs). Rendering-agnostic:
/// produces line segments instead of touching a System.Drawing.Graphics.
/// </summary>
public sealed class Turtle
{
    public const int MinTrailLen = 5;
    public const int MaxTrailLen = 10;
    public const double North = -Math.PI / 2;

    private int trailLen = MinTrailLen;

    public int TrailLen
    {
        get => trailLen;
        set
        {
            if (value < MinTrailLen || value > MaxTrailLen)
                throw new ArgumentOutOfRangeException(nameof(value));

            trailLen = value;
        }
    }

    public IReadOnlyList<Segment> Draw(Grammar grammar, double startX, double startY, double startAngle)
    {
        var segments = new List<Segment>();
        var stack = new Stack<(double X, double Y, double Angle)>();
        double x = startX, y = startY, angle = startAngle;

        foreach (var ch in grammar.Code)
        {
            switch (ch)
            {
                case '-':
                    angle -= grammar.Angle;
                    break;
                case '+':
                    angle += grammar.Angle;
                    break;
                case 'F':
                    var nx = x + trailLen * Math.Cos(angle);
                    var ny = y + trailLen * Math.Sin(angle);
                    segments.Add(new Segment(x, y, nx, ny));
                    x = nx;
                    y = ny;
                    break;
                case 'f':
                    x += trailLen * Math.Cos(angle);
                    y += trailLen * Math.Sin(angle);
                    break;
                case '[':
                    stack.Push((x, y, angle));
                    break;
                case ']':
                    (x, y, angle) = stack.Pop();
                    break;
            }
        }

        return segments;
    }
}
