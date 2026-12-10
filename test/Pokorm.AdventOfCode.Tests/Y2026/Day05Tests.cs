using Pokorm.AdventOfCode.Y2026.Days;

namespace Pokorm.AdventOfCode.Tests.Y2026;

public class Day05Tests(ILogger<Day05> logger) : DayTestBase
{
    [Fact]
    public void PartOne_1()
    {
        var day = new Day05(logger);

        var result = day.Solve(LinesFromSample(
                """
                [9] [*9] [/2] [1->9] [oct] [bksp]
                """));

        Assert.Equal(4268, result);
    }

    [Fact]
    public void PartOne_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day05(logger);

        var result = day.Solve(LinesForDay(day));

        Assert.Equal(23141, result);
    }

    /*[Fact]
    public void PartTwo_1()
    {
        var day = new Day05(logger);

        var result = day.SolveBonus(LinesFromSample(
                """
                ...
                """));

        Assert.Equal(-1, result);
    }

    [Fact]
    public void PartTwo_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day05(logger);

        var result = day.SolveBonus(LinesForDay(day));

        Assert.Equal(-1, result);
    }*/
    
    [Theory]
    [InlineData("[oct]", 123, 173)]
    [InlineData("[oct]", 9, 11)]
    [InlineData("[9]", 11, 119)]
    [InlineData("[9] [oct] [9]", 0, 119)]
    public void DoOperation(string ops, int input, int expected)
    {
        var day = new Day05(logger);

        var result = Day05.Parse(LinesFromSample(ops));

        var r = input;
        
        foreach (var o in result.Ops)
        {
            r = o.DoOperation(r);
        }

        Assert.Equal(expected, r);
    }
}
