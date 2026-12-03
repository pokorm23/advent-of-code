using System.Diagnostics;

namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/3
public class Day03(ILogger<Day03> logger)
{
    public long Solve(string[] lines)
    {
        var data = Parse(lines);
        var g = data.Grid;
        var s = 0L;

        Debug.Assert(g.Height == g.Width);

        foreach (var (c, p) in g.Values)
        {
            if (p != GridPoint.Tree)
            {
                continue;
            }

            for (var l = 1; ; l++)
            {
                var dv = new Vector(l, l);
                
                if (g.TryGetCoordInDirection(c, dv) is null)
                {
                    break;
                }
                
                List<Vector> dirs =
                [
                    dv,
                    new (0, l),
                    new (l, 0)
                ];

                var potencials = dirs.Select(x => g.TryGetCoordInDirection(c, x)).ToList();

                if (potencials.All(cc => cc is not null && g.Values[cc.Value] == GridPoint.Tree))
                {
                    s++;
                }
            }
        }

        return s;
    }

    public long SolveBonus(string[] lines)
    {
        var data = Parse(lines);

        var result = 0;

        return result;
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
