namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/3
public class Day03(ILogger<Day03> logger)
{
    public long Solve(string[] lines)
    {
        var data = Parse(lines);
        var g = data.Grid;
        var s = 0L;

        foreach (var (c, p) in g.Values)
        {
            if (p != GridPoint.Tree)
            {
                continue;
            }

            var diagC = g.TryGetCoordInDirection(c, Vector.BottomRigth);

            while (diagC is not null)
            {
                List<Coord> potencials =
                [
                    diagC.Value,
                    new (diagC.Value.X, c.Y),
                    new (c.X, diagC.Value.Y)
                ];

                if (potencials.All(cc => g.Values[cc] == GridPoint.Tree))
                {
                    s++;
                }

                diagC = g.TryGetCoordInDirection(diagC.Value, Vector.BottomRigth);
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
