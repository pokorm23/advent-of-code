using System.Diagnostics;

namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/3
public class Day03(ILogger<Day03> logger)
{
    public long Solve(string[] lines) => Solve(lines, false);

    public long SolveBonus(string[] lines) => Solve(lines, true);

    public long Solve(string[] lines, bool bonus)
    {
        var data = Parse(lines);
        var g = data.Grid;
        var s = 0L;

        Debug.Assert(g.Height == g.Width);

        var dirs = new Coord[3];

        foreach (var (c, p) in g.Values.Where(x => x.Value is GridPoint.Tree))
        {
            for (var dx = 1; dx < g.Width; dx++)
            {
                for (var dy = 0; dy < g.Height; dy++)
                {
                    if (!bonus && dy > 0)
                    {
                        break;
                    }

                    dirs[0] = new Coord(c.X + dx, dy + c.Y);
                    dirs[1] = new Coord(c.X + dx - dy, dy + dx + c.Y);
                    dirs[2] = new Coord(c.X + -dy, dx + c.Y);

                    if (dirs.All(cc => g.IsIn(cc) && g.Values[cc] == GridPoint.Tree))
                    {
                        s++;
                    }
                }
            }
        }

        return s;
    }

    private static DayData Parse(string[] lines)
    {
        var grid = Parser.ParseValuedGrid<GridPoint>(lines,
            c => c == '#' ? GridPoint.Tree : GridPoint.Ground);

        return new DayData(grid);
    }

    private record DayData(Grid<GridPoint> Grid) { }

    private enum GridPoint
    {
        Tree, Ground
    }
}
