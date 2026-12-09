namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/2
public class Day02(ILogger<Day02> logger)
{
    public long Solve(string[] lines)
    {
        var data = Parse(lines);

        var state = new RobotState();
        
        foreach (var i in data.Ins)
        {
            state = state.Advance(i);
        }

        var result = state.Distance;

        return result;
    }

    public long SolveBonus(string[] lines)
    {
        var data = Parse(lines);

        var counts = data.Ins.GroupBy(x => x)
                         .Select(x => (x.Key, x.Count()))
                         .ToList();

        var ins = new List<Color>();
        
        foreach (var c in Enum.GetValues<Color>()
                              .OrderBy(x => x is Color.r ? 0 : 1)
                              .ThenByDescending(x => x))
        {
            var count = counts.FirstOrDefault(x => x.Key == c);

            if (count.Item2 == 0)
            {
                continue;
            }
            
            ins.AddRange(Enumerable.Repeat(c, count.Item2));
        }

        var state = new RobotState();
        
        foreach (var i in ins)
        {
            state = state.Advance(i);
        }

        var result = state.Distance;

        return result;
    }

    static DayData Parse(string[] lines)
    {
        var ins = lines[0].Select(x => x switch
        {
            'r' => Color.r,
            'o' => Color.o,
            'y' => Color.y,
            'g' => Color.g,
            'b' => Color.b,
            'v' => Color.v,
            _ => throw new InvalidOperationException()
        });
        
        return new DayData(ins.ToArray());
    }

    record DayData(IReadOnlyCollection<Color> Ins)
    {

    }
    
    enum Color
    {
        r,o,y,g,b,v
    }

    readonly record struct RobotState
    {
        public int Location { get; init; }
        public int Distance { get; init; }

        public RobotState Advance(Color w)
        {
            var all = Enum.GetValues<Color>();
            var d = 0;

            for (var index = this.Location; ; index++)
            {
                var c = all[index % all.Length];

                if (c == w && d != 0)
                {
                    return new RobotState
                    {
                        Distance = this.Distance + d,
                        Location = index % all.Length
                    };
                }

                d++;
            }

            throw new Exception("out of range");
        }
    }
}
