using Pokorm.AdventOfCode.Y2026.Days;
using static Pokorm.AdventOfCode.Y2026.Days.Day04;

namespace Pokorm.AdventOfCode.Tests.Y2026;

public class Day04Tests(ILogger<Day04> logger) : DayTestBase
{
    [Fact]
    public void PartOne_1()
    {
        var day = new Day04(logger);

        var result = day.Solve(LinesFromSample(
                """
                rgbrgbrgbr
                ?rv
                o??v???y
                ??bg?v??
                ??b?????
                ???
                """));

        Assert.Equal(16, result);
    }

    [Fact]
    public void PartOne_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day04(logger);

        var result = day.Solve(LinesForDay(day));

        Assert.Equal(7904, result);
    }

    [Fact]
    public void PartTwo_1()
    {
        var day = new Day04(logger);

        var result = day.SolveBonus(LinesFromSample(
                """
                rro??
                ?g
                ?g???
                ??r?????
                ??g?
                ??
                yy?v?o
                ???v
                b?g??
                ?y??v?or
                ????r?o
                ??
                ?????
                ?r??v?r
                """));

        Assert.Equal(16, result);
    }

    [Fact]
    public void PartTwo_F()
    {
        using var _ = logger.BeginScope(XUnitFormattingState.NoColor);

        var day = new Day04(logger);

        var result = day.SolveBonus(LinesForDay(day));

        Assert.Equal(1613, result);
    }
    
    [Fact]
    public void CreatePatterns1()
    {
        var day = new Day04(logger);
 
        var barcode = Barcode.Parse("o??v???y");

        var p1 = day.CreatePatterns(1, barcode, []).ToList();

        Assert.Collection(p1, [b => Assert.Equal("o", b.ToString())] );

        var p2 = day.CreatePatterns(2, barcode, p1).ToList();

        Assert.Collection(p2, [
            b => Assert.Equal("oo", b.ToString()),
            b => Assert.Equal("ov", b.ToString()),
            b => Assert.Equal("oy", b.ToString()),
        ] );
    }
    
    [Fact]
    public void CreatePatterns2()
    {
        var day = new Day04(logger);
 
        var barcode = Barcode.Parse("??bg?v??");

        var p1 = day.CreatePatterns(1, barcode, []).ToList();

        Assert.Collection(p1, [
            b => Assert.Equal("b", b.ToString()),
            b => Assert.Equal("g", b.ToString()),
            b => Assert.Equal("v", b.ToString()),
        ] );

        var p2 = day.CreatePatterns(2, barcode, p1).ToList();

        Assert.Collection(p2, [
            b => Assert.Equal("bb", b.ToString()),
            b => Assert.Equal("gb", b.ToString()),
            b => Assert.Equal("vb", b.ToString()),
            b => Assert.Equal("bg", b.ToString()),
            b => Assert.Equal("gg", b.ToString()),
            b => Assert.Equal("vg", b.ToString()),
            b => Assert.Equal("bv", b.ToString()),
            b => Assert.Equal("gv", b.ToString()),
            b => Assert.Equal("vv", b.ToString()),
        ] );

        var p3 = day.CreatePatterns(3, barcode, p2).ToList();

        Assert.Collection(p3, [
            b => Assert.Equal("bbb", b.ToString()),
            b => Assert.Equal("gbb", b.ToString()),
            b => Assert.Equal("vbb", b.ToString()),
            b => Assert.Equal("bgb", b.ToString()),
            b => Assert.Equal("ggb", b.ToString()),
            b => Assert.Equal("vgb", b.ToString()),
            b => Assert.Equal("bvb", b.ToString()),
            b => Assert.Equal("gvb", b.ToString()),
            b => Assert.Equal("vvb", b.ToString()),
        ] );
    }
    
    [Theory]
    [InlineData("b", "v", false)]
    [InlineData("o??v", "o??y", false)]
    [InlineData("o??v", "o???", true)]
    [InlineData("o??v", "o??", true)]
    public void Barcode_EqualsSematically(string b, string f, bool expected)
    {
        Assert.Equal(expected, Barcode.Parse(f).EqualsSematically(Barcode.Parse(b)));
    }
    
    [Theory]
    [InlineData("o??v???y", "o", false)]
    [InlineData("o??v???y", "ovy", false)]
    [InlineData("o??v???y", "ooyvo", true)]
    [InlineData("o??v???y", "ovyvo", true)]
    [InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", "rrovbrgogryybvro", true)]
    public void CanFulfill(string b, string f, bool expected)
    {
        Assert.Equal(expected, FullBarcode.Parse(f).CanFulfill(Barcode.Parse(b)));
    }
    
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void GetInstructionCount(string b, int expected)
    {
        var day = new Day04(logger);

        Assert.Equal(expected, day.GetInstructionCount(Barcode.Parse(b)));
        Assert.Equal(expected, day.GetInstructionCount(Barcode.Parse(b)));
    }
    
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    [InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", 16)]
    public void GetInstructionCountFast(string b, int expected)
    {
        var day = new Day04(logger);

        Assert.Equal(expected, day.GetInstructionCountFast(Barcode.Parse(b)));
    }
}
