using System.Collections.Frozen;
using System.Diagnostics;

namespace Pokorm.AdventOfCode.Y2015.Days;

// https://adventofcode.com/2015/day/19
public class Day19(ILogger<Day19> logger)
{
    public long Solve(string[] lines)
    {
        var data = Parse(lines);

        var pos = new List<string>();

        var map = data.Replacements.ToLookup(x => x.From)
                      .Select(x => (x.Key, x.Select(y => y.To).ToHashSet()))
                      .ToFrozenDictionary(x => x.Key, x => x.Item2);

        var t = data.Text;
        var failLast = false;

        for (var i = 0; i < data.Text.Length; i++)
        {
            var start = i;
            var end = i + 1;

            if (failLast)
            {
                start--;
            }

            var sub = data.Text[start..end];

            if (map.TryGetValue(sub, out var values))
            {
                foreach (var v in values)
                {
                    var newV = t[..start] + v;

                    if (end < t.Length)
                    {
                        newV += t[end..];
                    }

                    pos.Add(newV);
                }

                failLast = false;

                continue;
            }

            if (failLast)
            {
                i--; // zkusime samostatne
                failLast = false;
            }
            else
            {
                failLast = true;
            }
        }

        var result = pos.Distinct().Count();

        return result;
    }

    public long SolveBonus(string[] lines)
    {
        var data = Parse(lines);

        var result = 0;

        return result;
    }

    private static DayData Parse(string[] lines)
    {
        var chunks = lines.StrParts2();

        var r = new List<Replacement>();

        foreach (var s in chunks.Item1)
        {
            var parts = s.FullSplit(" => ");

            Debug.Assert(parts.Length == 2);

            r.Add(new (parts[0], parts[1]));
        }

        var text = string.Join("", chunks.Item2);

        return new DayData(r, text);
    }

    private record DayData(IReadOnlyCollection<Replacement> Replacements, string Text) { }

    private record Replacement(string From, string To);
}
