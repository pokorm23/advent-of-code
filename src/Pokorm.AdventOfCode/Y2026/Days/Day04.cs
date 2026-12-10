using System.Collections.Frozen;
using System.Collections.Immutable;

namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/4
public class Day04(ILogger<Day04> logger)
{
    public int GetInstructionCount(Barcode barcode)
    {
        if (barcode.UniqueCount is 1 or 0)
        {
            return 1;
        }

        var result = 0;
        var builders = new List<FullBarcode>();

    steps: for (var i = 0; i < barcode.TotalCount; i++)
        {
            result++;
            var patternLenght = i + 1;

            var lastPatterns = builders.ToList();
            builders.Clear();

            foreach (var pattern in CreatePatterns(patternLenght, barcode, lastPatterns))
            {
                builders.Add(pattern);

                // o -> ovv
                if (pattern.UniqueCount < barcode.UniqueCount)
                {
                    continue;
                }

                // ovy
                var remainingBarcode = barcode.Skip(patternLenght);

                if (remainingBarcode.UniqueCount is 0)
                {
                    break steps;
                }

                if (pattern.CanFulfill(remainingBarcode))
                {
                    break steps;
                }
            }
        }

        return result;
    }

    public int GetInstructionCountFast(Barcode barcode)
    {
        if (barcode.UniqueCount is 1 or 0)
        {
            return 1;
        }

    steps: for (var i = 0; i < barcode.TotalCount; i++)
        {
            var patternLenght = i + 1;

            var barcodeChunks = barcode.Chunk(patternLenght).ToImmutableList();
            
            for (var j = 0; j < barcodeChunks.Count; j++)
            {
                for (var k = j + 1; k < barcodeChunks.Count; k++)
                {
                    var a = barcodeChunks[j];
                    var b = barcodeChunks[k];
                    
                    if (!a.EqualsSematically(b))
                    {
                        continue steps;
                    }
                }    
            }
            
            return patternLenght;
        }

        return barcode.TotalCount;
    }
    
    public IEnumerable<FullBarcode> CreatePatterns(int patternLenght, Barcode barcode, IReadOnlyCollection<FullBarcode> lastPatterns)
    {
        var selectedColor = barcode.Raw.Span[patternLenght - 1];

        if (selectedColor == Colors.Unknown)
        {
            foreach (var iterationColor in barcode.UniqueColors)
            {
                if (lastPatterns.Count == 0)
                {
                    char[] nextRaw = [iterationColor];

                    yield return new FullBarcode(nextRaw.AsMemory());
                }
                else
                {
                    foreach (var b in lastPatterns)
                    {
                        char[] nextRaw = [.. b.Raw.Span, iterationColor];

                        yield return new FullBarcode(nextRaw.AsMemory());
                    }
                }
            }
        }
        else
        {
            var iterationColor = selectedColor;

            if (lastPatterns.Count == 0)
            {
                char[] nextRaw = [iterationColor];

                yield return new FullBarcode(nextRaw.AsMemory());
            }
            else
            {
                foreach (var b in lastPatterns)
                {
                    char[] nextRaw = [.. b.Raw.Span, iterationColor];

                    yield return new FullBarcode(nextRaw.AsMemory());
                }
            }
        }
    }

    public long Solve(string[] lines)
    {
        var data = Parse(lines);

        var result = 0;
        
        foreach (var barcode in data.Barcodes)
        {
            result += GetInstructionCount(barcode);
        }

        return result;
    }

    public long SolveBonus(string[] lines)
    {
        var realBarcode = string.Join("", lines);
        
        var data = Parse([realBarcode]);

        var result = 0;
        
        foreach (var barcode in data.Barcodes)
        {
            result += GetInstructionCountFast(barcode);
        }

        return result;
    }

    private static DayData Parse(string[] lines)
    {
        var barcodes = new Barcode[lines.Length];

        for (var i = 0; i < lines.Length; i++)
        {
            barcodes[i] = Barcode.Parse(lines[i]);
        }

        return new DayData(barcodes);
    }

    public static class Colors
    {
        public const char Red = 'r';
        public const char Orange = 'o';
        public const char Yellow = 'y';
        public const char Green = 'g';
        public const char Blue = 'b';
        public const char Violet = 'v';
        public const char Unknown = '?';
    }

    public struct Barcode : IEquatable<Barcode>
    {
        public bool EqualsSematically(Barcode other)
        {
            var lenght = Math.Min(other.Raw.Length, this.Raw.Length);

            for (var i = 0; i < lenght; i++)
            {
                if (!(this.Raw.Span[i] == other.Raw.Span[i] || this.Raw.Span[i] == '?' || other.Raw.Span[i] == '?'))
                {
                    return false;
                }
            }

            return true;
        }

        public bool Equals(Barcode other) => this.Raw.Span.SequenceEqual(other.Raw.Span);

        public override bool Equals(object? obj) => obj is Barcode other && Equals(other);

        public override int GetHashCode() => this.Raw.GetHashCode();

        public static Barcode Parse(string line) => new (line.Trim().AsMemory());

        public override string ToString() => this.Raw.ToString();

        public Barcode(ReadOnlyMemory<char> raw)
        {
            this.Raw = raw;

            Span<char> seen = stackalloc char[7];
            var count = 0;

            foreach (var c in this.Raw.Span)
            {
                if (c == Colors.Unknown)
                {
                    this.HasUnknown = true;
                    continue;
                }
                
                if (count == 7)
                {
                    break;
                }

                if (!seen[..count].Contains(c))
                {
                    seen[count++] = c;
                }
            }

            this.UniqueColors = FrozenSet.Create(seen[..count]);
        }

        public ReadOnlyMemory<char> Raw { get; }

        public FrozenSet<char> UniqueColors { get; }

        public bool HasUnknown { get; }

        public int UniqueCount => this.UniqueColors.Count;

        public int TotalCount => this.Raw.Length;

        public Barcode Skip(int length)
        {
            if (length > this.TotalCount)
            {
                throw new InvalidOperationException("skipped more legnth than current barcode");
            }

            if (length == this.TotalCount)
            {
                return new Barcode(ReadOnlyMemory<char>.Empty);
            }

            var result = this.Raw.ToArray()[length..];

            return new Barcode(result.AsMemory());
        }

        public IEnumerable<Barcode> Chunk(int patternLenght)
        {
            return this.Raw.ToArray().Chunk(patternLenght).Select(x => new Barcode(x));
        }
    }

    public class FullBarcode
    {
        public static FullBarcode Parse(string line) => new (line.Trim().AsMemory());

        public FullBarcode(ReadOnlyMemory<char> raw)
        {
            this.Raw = raw;

            Span<char> seen = stackalloc char[6];
            var count = 0;

            foreach (var c in this.Raw.Span)
            {
                if (c == Colors.Unknown)
                {
                    throw new InvalidOperationException("full barcode cannot have unknown");
                }

                if (count == 6)
                {
                    break;
                }

                if (!seen[..count].Contains(c))
                {
                    seen[count++] = c;
                }
            }

            this.UniqueColors = FrozenSet.Create(seen[..count]);
        }

        public override string ToString() => this.Raw.ToString();

        public ReadOnlyMemory<char> Raw { get; }

        public FrozenSet<char> UniqueColors { get; }

        public int UniqueCount => this.UniqueColors.Count;

        public int TotalCount => this.Raw.Length;

        public bool CanFulfill(Barcode remainingBarcode)
        {
            for (var i = 0; i < remainingBarcode.Raw.Span.Length; i++)
            {
                var pivot = remainingBarcode.Raw.Span[i];
                var c = this.Raw.Span[i % this.TotalCount];

                if (pivot != c && pivot is not Colors.Unknown)
                {
                    return false;
                }
            }

            return true;
        }
    }

    private record DayData(IReadOnlyCollection<Barcode> Barcodes) { }
}
