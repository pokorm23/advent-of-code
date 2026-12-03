using Pokorm.AdventOfCode.Y2026.Days;

namespace Pokorm.AdventOfCode.Tests.Y2026;

public class Day03Tests(ILogger<Day03> logger) : DayTestBase
{
    [Theory]
    [MemberData(nameof(PartOneData))]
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

    [Theory]
    [MemberData(nameof(PartTwoData))]
    public void PartTwo_1(string input, int squares)
    {
        var day = new Day03(logger);

        var result = day.SolveBonus(LinesFromSample(input));

        Assert.Equal(squares, result);
    }

    [Fact]
    public void PartTwo_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day03(logger);

        var result = day.SolveBonus(LinesForDay(day));

        Assert.Equal(1147, result);
    }
    
    
    public static TheoryData<string, int> PartOneData =>
        new ()
        {
            {"""
             #...#
             .....
             .....
             .....
             #...#
             """, 1},
            {"""
                        .#..#
                        .....
                        .....
                        .#..#
                        .....
                        """, 1},
            {"""
                        .....
                        .....
                        .##..
                        .##..
                        .....
                        """, 1},
            {"""
                        #.###
                        .##.#
                        ##.##
                        .#.#.
                        .##.#
                        """, 1},
            {"""
                        #..#
                        .##.
                        .##.
                        #..#
                        """, 2},
            {"""
                        #...#
                        .....
                        ..#.#
                        .....
                        #.#.#
                        """, 2},
            {"""
                        #...#..
                        .......
                        ..#...#
                        .......
                        #...#..
                        .......
                        ..#...#
                        """, 2},
            {"""
                        .##..
                        .##.#
                        .....
                        #.##.
                        ..##.
                        """, 2},
            {"""
                        #.#.#
                        .....
                        #.#.#
                        .....
                        #.#.#
                        """, 5},
            {"""
                        #####
                        #####
                        #####
                        #####
                        #####
                        """, 30},
        };
    
     public static TheoryData<string, int> PartTwoData =>
        new ()
        {
            {"""
             #...#
             .....
             .....
             .....
             #...#
             """, 1},
            {"""
                        .#...
                        ....#
                        .....
                        #....
                        ...#.
                        """, 1},
            {"""
                        ..#..
                        .....
                        #...#
                        .....
                        ..#..
                        """, 1},
            {"""
                        ....#..
                        .......
                        #......
                        .......
                        ......#
                        .......
                        ..#....
                        """, 1},
            {"""
                        #..#..#
                        .......
                        .......
                        #..#..#
                        .......
                        .......
                        #..#..#
                        """, 6},
            {"""
                        ..#....
                        ....#..
                        .#....#
                        ...#...
                        #....#.
                        ..#....
                        ....#..
                        """, 6},
            {"""
                        #.###
                        .##.#
                        ##.##
                        .#.#.
                        .##.#
                        """, 5},
            {"""
                        #######
                        #######
                        #######
                        #######
                        #######
                        #######
                        #######
                        """, 196},
        };
}
