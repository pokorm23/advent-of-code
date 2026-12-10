namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/5
public class Day05(ILogger<Day05> logger)
{
    public long Solve(string[] lines)
    {
        var data = Parse(lines);

        var a = Get1(data.Ops).ToHashSet();
        var b = Get2(data.Ops).ToHashSet();
        var c = Get3(data.Ops).ToHashSet();

        HashSet<int> final = [.. a, .. b, .. c];

        return final.Sum();
    }

    public IEnumerable<int> Get1(IReadOnlyCollection<IButton> d)
    {
        return d.Select(x => x.DoOperation(0));
    }

    public IEnumerable<int> Get2(IReadOnlyCollection<IButton> dd)
    {
        var d = dd.ToList();

        for (var i = 0; i < d.Count; i++)
        {
            for (var j = 0; j < d.Count; j++)
            {
                yield return d[j].DoOperation(d[i].DoOperation(0));
            }
        }
    }

    public IEnumerable<int> Get3(IReadOnlyCollection<IButton> dd)
    {
        var d = dd.ToList();

        for (var i = 0; i < d.Count; i++)
        {
            for (var j = 0; j < d.Count; j++)
            {
                for (var k = 0; k < d.Count; k++)
                {
                    yield return d[k].DoOperation(d[j].DoOperation(d[i].DoOperation(0)));
                }
            }
        }
    }

    public long SolveBonus(string[] lines)
    {
        var data = Parse(lines);

        var result = 0;

        return result;
    }

    public static DayData Parse(string[] lines)
    {
        var all = string.Join("", lines);

        var opRaw = all.FullSplit(" ");

        var ops = new List<IButton>();

        foreach (var se in opRaw)
        {
            var s = se.Trim('[', ']');

            if (s == "oct")
            {
                ops.Add(new Octal());
            }
            else if (s == "bksp")
            {
                ops.Add(new Backspace());
            }
            else if (s.Contains("->"))
            {
                var spl = s.FullSplit("->").Nums2();
                ops.Add(new Replace((int) spl.Item1, (int) spl.Item2));
            }
            else if (s.StartsWith("*"))
            {
                ops.Add(new Multiply(int.Parse(new string(s.Skip(1).ToArray()))));
            }
            else if (s.StartsWith("/"))
            {
                ops.Add(new Divide(int.Parse(new string(s.Skip(1).ToArray()))));
            }
            else
            {
                ops.Add(new Append(int.Parse(s)));
            }
        }

        return new DayData(ops);
    }

    public interface IButton
    {
        int DoOperation(int input);
    }

    public record Append(int A) : IButton
    {
        public int DoOperation(int input)
        {
            if (input == 0)
            {
                return this.A;
            }

            var b = new Base10(input);

            var dd = new int[b.NumberOfDigits + 1];

            b.Digits.CopyTo(dd, 0);
            dd[^1] = this.A;

            return new Base10(dd).Input;
        }
    }

    public record Multiply(int A) : IButton
    {
        public int DoOperation(int input) => input * this.A;
    }

    public record Divide(int A) : IButton
    {
        public int DoOperation(int input) => input / this.A;
    }

    public record Base10
    {
        public Base10(int input)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(input);

            this.Input = input;

            this.NumberOfDigits = input <= 0 ? 1 : (int) Math.Log10(input) + 1;
            this.Digits = new int[this.NumberOfDigits];

            var v = input;
            for (var i = this.NumberOfDigits - 1; i >= 0; i--)
            {
                (v, this.Digits[i]) = Math.DivRem(v, 10);
            }
        }

        public Base10(int[] digits)
        {
            var startIndex = 0;
            while (startIndex < digits.Length - 1 && digits[startIndex] == 0)
            {
                startIndex++;
            }

            this.Digits = digits[startIndex..];
            this.NumberOfDigits = this.Digits.Length;

            var result = 0;
            for (var i = 0; i < this.NumberOfDigits; i++)
            {
                result = (result * 10) + this.Digits[i];
            }
            this.Input = result;
        }

        public int Input { get; }

        public int NumberOfDigits { get; }

        public int[] Digits { get; }
    }

    public record Replace(int A, int B) : IButton
    {
        public int DoOperation(int input)
        {
            var b = new Base10(input);

            var newDigits = new int[b.NumberOfDigits];

            for (var i = 0; i < b.Digits.Length; i++)
            {
                var d = b.Digits[i];

                newDigits[i] = d == this.A ? this.B : d;
            }

            var newBase = new Base10(newDigits);

            return newBase.Input;
        }
    }

    public record Octal() : IButton
    {
        public int DoOperation(int input)
        {
            var result = 0;
            var multiplier = 1;

            while (input > 0)
            {
                result += (input & 7) * multiplier;
                input >>= 3;
                multiplier *= 10;
            }

            return result;
        }
    }

    public record Backspace() : IButton
    {
        public int DoOperation(int input)
        {
            if (input < 10)
            {
                return 0;
            }

            return input / 10;
        }
    }

    public record DayData(IReadOnlyCollection<IButton> Ops) { }
}
