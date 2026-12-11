namespace Pokorm.AdventOfCode.Y2026.Days;

// https://adventofcode.com/2026/day/5
public class Day05(ILogger<Day05> logger)
{
    public ulong Solve(string[] lines)
    {
        var data = Parse(lines);

        return Solve(data.Ops, 3, null);
    }

    public ulong SolveBonus(string[] lines)
    {
        var data = Parse(lines);

        return Solve(data.Ops, null, 4);
    }

    public ulong Solve(IReadOnlyCollection<IButton> ops, int? maxDepth, int? maxDigits)
    {
        var ctx = new SolveContext(ops, maxDepth, maxDigits);

        foreach (var b in ops)
        {
            SolveOne(1, 0, b, ctx);
        }

        return ctx.Seen.Aggregate(0UL, (a, s) => a + s);
    }

    public void SolveOne(int depth, ulong value, IButton op, SolveContext context)
    {
        if (context.MaxDepth is { } mdd && depth > mdd)
        {
            return;
        }

        var r = op.DoOperation(value);

        if (context.MaxDigits is { } md && DigitCounter.CountDigits(r) > md)
        {
            r = value;
        }

        if (!context.Seen.Add(r) && !context.MaxDepth.HasValue)
        {
            return;
        }

        foreach (var o in context.Ops)
        {
            SolveOne(depth + 1, r, o, context);
        }
    }

    public record SolveContext(IReadOnlyCollection<IButton> Ops, int? MaxDepth, int? MaxDigits)
    {
        public HashSet<ulong> Seen { get; } = [];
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
        ulong DoOperation(ulong input);
    }

    public record Append(int A) : IButton
    {
        public ulong DoOperation(ulong input)
        {
            if (input == 0)
            {
                return (ulong) this.A;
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
        public ulong DoOperation(ulong input) => input * (ulong) this.A;
    }

    public record Divide(int A) : IButton
    {
        public ulong DoOperation(ulong input) => input / (ulong) this.A;
    }

    public record Base10
    {
        public Base10(ulong input)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(input);

            this.Input = input;

            this.NumberOfDigits = input <= 0 ? 1 : DigitCounter.CountDigits(input);
            this.Digits = new int[this.NumberOfDigits];

            var v = input;

            for (var i = this.NumberOfDigits - 1; i >= 0; i--)
            {
                (v, var d) = Math.DivRem(v, 10);

                this.Digits[i] = (int) d;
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

            var result = 0UL;

            for (var i = 0; i < this.NumberOfDigits; i++)
            {
                result = result * 10UL + (ulong) this.Digits[i];
            }

            this.Input = result;
        }

        public ulong Input { get; }

        public int NumberOfDigits { get; }

        public int[] Digits { get; }
    }

    public record Replace(int A, int B) : IButton
    {
        public ulong DoOperation(ulong input)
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
        public ulong DoOperation(ulong input)
        {
            var result = 0UL;
            var multiplier = 1;

            while (input > 0)
            {
                result += (input & 7) * (ulong) multiplier;
                input >>= 3;
                multiplier *= 10;
            }

            return result;
        }
    }

    public record Backspace() : IButton
    {
        public ulong DoOperation(ulong input)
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
