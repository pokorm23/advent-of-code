using Pokorm.AdventOfCode.Y2026.Days;

namespace Pokorm.AdventOfCode.Tests.Y2026;

public class Day06Tests(ILogger<Day06> logger) : DayTestBase
{
    [Fact]
    public void PartOne_1()
    {
        var day = new Day06(logger);

        var result = day.Solve(LinesFromSample(
                """
                7-8
                6-9,8
                1-4,6
                5-7,6,2
                9-2,4
                3-1
                8-3
                """));

        Assert.Equal(6, result);
    }

    [Fact]
    public void PartOne_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day06(logger);

        var result = day.Solve(LinesForDay(day));

        Assert.Equal(887, result);
    }

    [Fact]
    public void PartTwo_1()
    {
        var day = new Day06(logger);

        var result = day.SolveBonus(LinesFromSample(
                """
                7-8
                6-9,8
                1-4,6
                5-7,6,2
                9-2,4
                3-1
                8-3
                """));

        Assert.Equal("12,22", result);
    }

    [Fact]
    public void PartTwo_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day06(logger);

        var result = day.SolveBonus(LinesForDay(day));

        Assert.Equal("x,y", result);
    }
}
