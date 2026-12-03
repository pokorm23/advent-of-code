using Pokorm.AdventOfCode.Y2026.Days;

namespace Pokorm.AdventOfCode.Tests.Y2026;

public class Day01Tests(ILogger<Day01> logger) : DayTestBase
{
    [Fact]
    public void PartOne_1()
    {
        var day = new Day01(logger);

        var result = day.Solve(LinesFromSample(
                """
                57
                57
                55
                57
                76
                78
                57
                45
                43
                78
                43
                76
                43
                78
                57
                45
                57
                76
                43
                43
                76
                """));

        Assert.Equal(186276, result);
    }

    [Fact]
    public void PartOne_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day01(logger);

        var result = day.Solve(LinesForDay(day));

        Assert.Equal(136963232, result);
    }

    [Fact]
    public void PartTwo_1()
    {
        var day = new Day01(logger);

        var result = day.SolveBonus(LinesFromSample(
            """
            57
            57
            55
            57
            76
            78
            57
            45
            43
            78
            43
            76
            43
            78
            57
            45
            57
            76
            43
            43
            76
            """));

        Assert.Equal(193050, result);
    }

    [Fact]
    public void PartTwo_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day01(logger);

        var result = day.SolveBonus(LinesForDay(day));

        Assert.Equal(482478000, result);
    }
}
