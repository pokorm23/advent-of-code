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
            
            logger.LogInformation(state.ToString());
        }

        var result = state.Distance;

        return result;
    }

    public long SolveBonus(string[] lines)
    {
        var data = Parse(lines);

        var result = 0;

        return result;
    }

    static DayData Parse(string[] lines)
    {
        var ins = lines[0].ToCharArray();
        
        return new DayData(ins);
    }

    record DayData(IReadOnlyCollection<char> Ins)
    {

    }

    readonly record struct RobotState
    {
        public int Location { get; init; }
        public int Distance { get; init; }

        public RobotState Advance(char w)
        {
            var all = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";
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
