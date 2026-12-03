using System.Runtime.InteropServices;
using Pokorm.AdventOfCode.Y2026.Days;

namespace Pokorm.AdventOfCode.Tests.Y2026;

public class Day02Tests(ILogger<Day02> logger) : DayTestBase
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void PartOne_1(string input, int expected)
    {
        var day = new Day02(logger);

        var result = day.Solve(LinesFromSample(input));

        Assert.Equal(expected, result);
    }

    [Fact]
    public void PartOne_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day02(logger);

        var result = day.Solve(LinesForDay(day));

        Assert.Equal(3337, result);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void PartTwo_1(string input, int expected)
    {
        var day = new Day02(logger);

        var result = day.SolveBonus(LinesFromSample(input));

        Assert.Equal(expected, result);
    }

    [Fact]
    public void PartTwo_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day02(logger);

        var result = day.SolveBonus(LinesForDay(day));

        Assert.Equal(5539, result);
    }
}
