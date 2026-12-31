using System;
using System.Linq;
using Web.Core.Lsystems;
using Xunit;

namespace Web.Core.Tests.Lsystems;

public class GrammarTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 9)]
    [InlineData(2, 81)]
    [InlineData(3, 729)]
    [InlineData(4, 6561)]
    public void FCount_AfterNSteps_IsPowerOfNine(int steps, int expectedF)
    {
        var grammar = Grammar.CreateDefault();
        grammar.Step = steps;
        Assert.Equal(expectedF, grammar.Code.Count(c => c == 'F'));
    }

    [Fact]
    public void Step1_CodeEqualsRule()
    {
        var grammar = Grammar.CreateDefault();
        grammar.Step = 1;
        Assert.Equal(Grammar.DefaultRule, grammar.Code);
        Assert.Equal(21, grammar.Code.Length);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Brackets_AreBalanced(int steps)
    {
        var grammar = Grammar.CreateDefault();
        grammar.Step = steps;
        Assert.Equal(
            grammar.Code.Count(c => c == '['),
            grammar.Code.Count(c => c == ']'));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(Grammar.MaxSteps + 1)]
    public void Step_OutOfRange_Throws(int steps)
    {
        var grammar = Grammar.CreateDefault();
        Assert.Throws<ArgumentOutOfRangeException>(() => grammar.Step = steps);
    }
}
