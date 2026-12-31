using System;
using System.Linq;
using Web.Core.Lsystems;
using Xunit;

namespace Web.Core.Tests.Lsystems;

public class TurtleTests
{
    private static Turtle MakeTurtle(int trailLen = Turtle.MinTrailLen) =>
        new() { TrailLen = trailLen };

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 9)]
    [InlineData(2, 81)]
    [InlineData(3, 729)]
    [InlineData(4, 6561)]
    public void SegmentCount_MatchesFCount(int steps, int expectedSegments)
    {
        var grammar = Grammar.CreateDefault();
        grammar.Step = steps;
        var segments = MakeTurtle().Draw(grammar, 0, 0, Turtle.North);
        Assert.Equal(expectedSegments, segments.Count);
    }

    [Fact]
    public void Step0_North_DrawsSingleUpwardSegment()
    {
        var grammar = Grammar.CreateDefault();
        grammar.Step = 0;
        var segments = MakeTurtle().Draw(grammar, 10, 20, Turtle.North);
        var only = Assert.Single(segments);
        Assert.Equal(10, only.X1);
        Assert.Equal(20, only.Y1);
        Assert.Equal(10, only.X2, 1e-6);
        Assert.Equal(20 - Turtle.MinTrailLen, only.Y2, 1e-6);
    }

    [Fact]
    public void Turns_RespectGrammarAngle()
    {
        // square: F-F-F-F with angle = 90 degrees
        var grammar = new Grammar("F-F-F-F", "", "", "", Math.PI / 2);
        var segments = MakeTurtle().Draw(grammar, 0, 0, 0);

        Assert.Equal(4, segments.Count);
        Assert.Equal(5, segments[0].X2, 1e-6); // east
        Assert.Equal(0, segments[0].Y2, 1e-6);
        Assert.Equal(5, segments[1].X1, 1e-6);
        Assert.Equal(-5, segments[1].Y2, 1e-6); // north after right turn (y up)
        // closed square: last segment ends where we started
        Assert.Equal(0, segments[3].X2, 1e-6);
        Assert.Equal(0, segments[3].Y2, 1e-6);
    }

    [Fact]
    public void Brackets_PushAndPopState()
    {
        var grammar = new Grammar("F[FF]F", "", "", "", Math.PI / 2);
        var segments = MakeTurtle().Draw(grammar, 0, 0, 0);

        Assert.Equal(4, segments.Count);
        // branch [FF] starts and ends at the base point
        Assert.Equal(5, segments[1].X1, 1e-6);
        Assert.Equal(15, segments[2].X2, 1e-6);
        // final F resumes from the pushed state (x=5), not from 15
        Assert.Equal(5, segments[3].X1, 1e-6);
        Assert.Equal(10, segments[3].X2, 1e-6);
    }

    [Theory]
    [InlineData(Turtle.MinTrailLen - 1)]
    [InlineData(Turtle.MaxTrailLen + 1)]
    public void TrailLen_OutOfRange_Throws(int len)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MakeTurtle().TrailLen = len);
    }
}
