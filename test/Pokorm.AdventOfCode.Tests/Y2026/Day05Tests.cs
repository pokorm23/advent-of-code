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

        Assert.Equal(4268UL, result);
    }

    [Fact]
    public void PartOne_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day05(logger);

        var result = day.Solve(LinesForDay(day));

        Assert.Equal(23141UL, result);
    }

    [Fact]
    public void PartTwo_1()
    {
        var day = new Day05(logger);

        var result = day.SolveBonus(LinesFromSample(
                """
                [9] [*9] [/2] [1->9] [oct] [bksp]
                """));

        Assert.Equal(35332647UL, result);
    }

    [Fact]
    public void PartTwo_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day05(logger);

        var result = day.SolveBonus(LinesForDay(day));

        Assert.Equal(40354128UL, result);
    }
    
    [Theory]
    [InlineData("[*2]", 4096, 8192)]
    [InlineData("[*2]", 8192, 8192)]
    public void SolveOne(string ops, ulong input, ulong expected)
    {
        var day = new Day05(logger);

        var result = Day05.Parse(LinesFromSample(ops));

        var ctx = new Day05.SolveContext([], 1, 4);

        day.SolveOne(1, input, result.Ops.FirstOrDefault()!, ctx);

        Assert.Equal(expected, ctx.Seen.FirstOrDefault());
    }
    
    [Theory]
    [InlineData("[oct]", 123, 173)]
    [InlineData("[oct]", 9, 11)]
    [InlineData("[9]", 11, 119)]
    [InlineData("[9] [oct] [9]", 0, 119)]
    public void DoOperation(string ops, ulong input, ulong expected)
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
