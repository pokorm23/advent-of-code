namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/1
public class Day01(ILogger<Day01> logger)
{
    public long Solve(string[] lines)
    {
        var data = Parse(lines);

        var counts = data.Ids.GroupBy(x => x)
                         .OrderByDescending(x => x.Count())
                         .Take(3)
                         .ToList();
        
        var result = counts.Aggregate(1, (a,b) => a*b.Key);

        return result;
    }

    public long SolveBonus(string[] lines)
    {
        var data = Parse(lines);
 
        var counts = data.Ids.GroupBy(x => x)
                         .OrderBy(x => x.Count())
                         .Take(3)
                         .ToList();
        
        var result = counts.Aggregate(1, (a,b) => a*b.Key);
 
        return result;
    }

    static DayData Parse(string[] lines)
    {
        var ids = lines.Select(x => int.Parse(x));
        
        return new DayData(ids.ToList());
    }

    record DayData(IReadOnlyCollection<int> Ids)
    {

    }
}
