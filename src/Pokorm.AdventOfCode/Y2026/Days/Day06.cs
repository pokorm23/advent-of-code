using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics;

namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/6
public class Day06(ILogger<Day06> logger)
{
    public long Solve(string[] lines)
    {
        var data = Parse(lines);

        var pairs = data.CreatePairs().ToHashSet();

        var grid = Grid.FromPairs(pairs);

        var r = grid.GetInnerGrid();
        
        while (true)
        {
            if (r is int num)
            {
                return num;
            }
            
            if (r is Grid g)
            {
                r = g.GetInnerGrid();
                continue;
            }

            throw new UnreachableException();
        }
    }

    public long SolveBonus(string[] lines)
    {
        var data = Parse(lines);

        var result = 0;

        return result;
    }

    static DayData Parse(string[] lines)
    {
        var manual = new List<(int, int[])>();

        foreach (var line in lines)
        {
            if (line.FullSplit('-') is [var f, var s]
                && s.FullSplit(',') is [..var other]
                && int.TryParse(f, out var a)
                && other.Select(x => int.TryParse(x, out var xx) ? xx : -1).ToArray() is var b)
            {
                manual.Add((a, b));
            }
        }

        return new DayData(manual);
    }

    readonly record struct Pair(Light A, Light B)
    {
        public bool Equals(Pair other) => (this.A.Id, this.B.Id) == (other.A.Id, other.B.Id)
                                         || (this.B.Id, this.A.Id) == (other.A.Id, other.B.Id);

        public override int GetHashCode() =>this.A.Id <= this.B.Id
                                                ? HashCode.Combine(this.A, this.B)
                                                : HashCode.Combine(this.B, this.A);
    }

    record DayData(IReadOnlyCollection<(int, int[])> Manual)
    {
        public IEnumerable<Pair> CreatePairs()
        {
            var lights = new ConcurrentDictionary<int, Light>();
            
            foreach (var (a,b) in this.Manual)
            {
                foreach (var c in b)
                {
                    var aa = lights.GetOrAdd(a, x => new Light(x));
                    var cc = lights.GetOrAdd(c, x => new Light(x));
                    
                    yield return new (aa, cc);
                }
            }
        }
    }

    union PuzzleResult(Grid, int);

    sealed record Light(int Id)
    {
        public bool Equals(Light? other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return this.Id == other.Id;
        }

        public override int GetHashCode() => this.Id;

        public int EdgeCount { get; set; }
    }

    private class Grid
    {
        public static Grid FromPairs(IReadOnlySet<Pair> pairs)
        {
            var dict = new HashSet<Light>();

            foreach (var pair in pairs)
            {
                dict.Add(pair.A);
                dict.Add(pair.B);
                pair.A.EdgeCount++;
                pair.B.EdgeCount++;
            }

            return new (dict, pairs.ToHashSet());
        }

        public Grid(HashSet<Light> lights, HashSet<Pair> pairs)
        {
            this.Lights = lights;
            this.Pairs = pairs;
        }

        public PuzzleResult GetInnerGrid()
        {
            if (this.Lights.Count == 1)
            {
                return this.Lights.Single().Id;
            }

            var pairs = Pairs.ToHashSet();
            
            foreach (var light in this.Lights.Where(x => x.EdgeCount < 4).ToHashSet())
            {
                var sibling = pairs.Where(x => x.A.Id == light.Id
                                               || x.B.Id == light.Id);

                foreach (var pair in sibling)
                {
                    pair.A.EdgeCount--;
                    pair.B.EdgeCount--;
                }

                this.Lights.Remove(light);
            }

            return new Grid(this.Lights, pairs);
        }

        public HashSet<Light> Lights { get; }
        public HashSet<Pair> Pairs { get; }
    }   
}
