using Pokorm.AdventOfCode.Y2026.Days;

namespace Pokorm.AdventOfCode.Tests.Y2026;

public class Day03Tests(ILogger<Day03> logger) : DayTestBase
{
    [Theory]
    [InlineData("""
                #...#
                .....
                .....
                .....
                #...#
                """, 1)]
    [InlineData("""
                .#..#
                .....
                .....
                .#..#
                .....
                """, 1)]
    [InlineData("""
                .....
                .....
                .##..
                .##..
                .....
                """, 1)]
    [InlineData("""
                #.###
                .##.#
                ##.##
                .#.#.
                .##.#
                """, 1)]
    [InlineData("""
                #..#
                .##.
                .##.
                #..#
                """, 2)]
    [InlineData("""
                #...#
                .....
                ..#.#
                .....
                #.#.#
                """, 2)]
    [InlineData("""
                #...#..
                .......
                ..#...#
                .......
                #...#..
                .......
                ..#...#
                """, 2)]
    [InlineData("""
                .##..
                .##.#
                .....
                #.##.
                ..##.
                """, 2)]
    [InlineData("""
                #.#.#
                .....
                #.#.#
                .....
                #.#.#
                """, 5)]
    [InlineData("""
                #####
                #####
                #####
                #####
                #####
                """, 30)]
    public void PartOne_1(string input, int squares)
    {
        var day = new Day03(logger);

        var result = day.Solve(LinesFromSample(input));

        Assert.Equal(squares, result);
    }

    [Fact]
    public void PartOne_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day03(logger);

        var result = day.Solve(LinesForDay(day));

        Assert.Equal(303, result);
    }

    /*[Fact]
    public void PartTwo_1()
    {
        var day = new Day03(logger);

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

        var day = new Day03(logger);

        var result = day.SolveBonus(LinesForDay(day));

        Assert.Equal(-1, result);
    }*/
}
