using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Numerics;
using Vector = Pokorm.AdventOfCode.Helpers.Vector;

namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/6
public class Day06(ILogger<Day06> logger)
{
    public long Solve(string[] lines)
    {
        var data = Parse(lines);

        var pairs = data.CreatePairs().ToHashSet();

        var grid = new PuzzleGrid(pairs);

        var r = grid.GetInnerGrid();
        
        while (r.Lights.Count > 1)
        {
            r = r.GetInnerGrid();
        }

        return r.Lights.First().Key.Id;
    }

    public string SolveBonus(string[] lines)
    {
        var data = Parse(lines);

        var pairs = data.CreatePairs().ToHashSet();

        var grid = new PuzzleGrid(pairs);

        HashSet<LightPosition> knownCoords = [
            new LightPosition(new Light(1), new Coord(47, 30)),
            new LightPosition(new Light(2), new Coord(29,59)),
            new LightPosition(new Light(3), new Coord(56,35)),
        ];

        var lightToFind = new Light(2026);

        var c = SolveBonusInner(grid, knownCoords, lightToFind);

        return $"{c.X},{c.Y}";
    }

    public Coord SolveBonusInner(PuzzleGrid grid, HashSet<LightPosition> knownCoords, Light lightToFind)
    {
        // assume, that all in knowCoords are linearly independant and there are at lest 2 of them
        var ar = knownCoords.ToArray();
        var a = ar[0];
        var b = ar[1];

        var va = grid.FindId(a.Light, lightToFind);
        var vb = grid.FindId(b.Light, lightToFind);
        
        foreach (var aa in GetPossibleTransforms(va))
        {
            foreach (var bb in GetPossibleTransforms(vb))
            {
                // if both go into same coord in the grid
                var realA = aa + new Vector(a.Location.X, a.Location.Y);
                var realB = bb + new Vector(b.Location.X, b.Location.Y);

                if (realA == realB)
                    return new Coord(realA.X, realA.Y);
            }
        }

        throw new InvalidOperationException("common coord not found");
    }

    public IEnumerable<Vector> GetPossibleTransforms(Vector k)
    {
        foreach (var diag in Enumerable.Range(0, 2))
        {
            foreach (var sign in Enumerable.Range(0, 4))
            {
                var a = (diag, sign) switch
                {
                    (0, 0 or 1) => 1,
                    (0, 2 or 3) => -1,
                    _           => 0,
                };
                
                var b = (diag, sign) switch
                {
                    (1, 0 or 1) => 1,
                    (1, 2 or 3) => -1,
                    _           => 0,
                };
                
                var c = (diag, sign) switch
                {
                    (1, 0 or 2) => 1,
                    (1, 1 or 3) => -1,
                    _           => 0,
                };
                
                var d = (diag, sign) switch
                {
                    (0, 0 or 2) => 1,
                    (0, 1 or 3) => -1,
                    _           => 0,
                };

                var rx = a* k.X +  b*k.Y;
                var ry = c*k.X + d*k.Y;

                yield return new Vector(rx,ry);
            }
        }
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

    public readonly record struct Pair(Light A, Light B)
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

    public readonly record struct Light(int Id);

    public readonly record struct LightPosition(Light Light, Coord Location);

    public class PuzzleGrid
    {
        public PuzzleGrid(Light singleGrid)
        {
            this.Lights = new[] { singleGrid}.ToImmutableDictionary(x => x, _ => 0);
            this.Pairs = [];
        }
        
        public PuzzleGrid(IReadOnlyCollection<Pair> pairs)
        {
            var dict = new ConcurrentDictionary<Light, int>();

            foreach (var pair in pairs.Distinct())
            {
                dict.AddOrUpdate(pair.A, 1, x => x + 1);
                dict.AddOrUpdate(pair.B, 1, x => x + 1);
            }

            this.Lights = dict.ToImmutableDictionary();
            this.Pairs = pairs.ToImmutableHashSet();
        }

        public PuzzleGrid GetInnerGrid()
        {
            if (this.Lights.Count == 1)
            {
                throw new InvalidOperationException("no inner grid");
            }

            var pairs = Pairs.ToHashSet();
            var someInnerPair = this.Lights.First().Key;

            foreach (var (light, edgeCount) in this.Lights)
            {
                if (edgeCount >= 4)
                {
                    someInnerPair = light;    
                    continue;
                }
                
                var sibling = pairs.Where(x => x.A.Id == light.Id
                                               || x.B.Id == light.Id);

                foreach (var pair in sibling)
                {
                    pairs.Remove(pair);
                }
            }

            if (pairs.Count == 0)
            {
                return new (someInnerPair);
            }

            return new PuzzleGrid(pairs);
        }

        public Vector FindId(Light source, Light target)
        {
            // source is at (0, 0)
            // target will be at some vector in source's coord-system as source in center
            
            // use BFS to find a path to the targer
            var ss = GetFromPosition(new LightPosition(source, Coord.Zero), target);
            
            return new (ss.Location.X, ss.Location.Y);
        }

        private LightPosition GetFromPosition(LightPosition position, Light target)
        {
            var q = new Queue<LightPosition>();

            q.Enqueue(position);

            // pos -> isOpen
            var status = new ConcurrentDictionary<LightPosition, bool>();

            status.TryAdd(position, true);

            var d = new ConcurrentDictionary<LightPosition, int>();

            var p = new ConcurrentDictionary<LightPosition, List<LightPosition>>();

            var t = new List<HashSet<LightPosition>>();

            while (q.Count > 0)
            {
                var v = q.Dequeue();

                if (v.Light == target)
                    return v;

                var next = GetNextPositions(v).ToHashSet();

                t.Add(next);

                foreach (var w in next)
                {
                    if (!status.TryGetValue(w, out var _))
                    {
                        status.TryAdd(w, true);

                        var vd = d.TryGetValue(v, out var x) ? x : 0;

                        d.AddOrUpdate(w, vd + 1, (_, c) => vd + 1);

                        q.Enqueue(w);
                    }

                    p.AddOrUpdate(w, [ v ], (_, c) =>
                    {
                        c.Add(v);

                        return c;
                    });
                }

                status.AddOrUpdate(v, false, (_, _) => false);
            }

            throw new InvalidOperationException("path not found");
        }

        private IEnumerable<LightPosition> GetNextPositions(LightPosition lightPosition)
        {
            throw new NotImplementedException();
        }

        public ImmutableDictionary<Light, int> Lights { get; }
        public ImmutableHashSet<Pair> Pairs { get; }
    }   
}
