namespace com.fabioscagliola.AdventOfCode2026.Test;

public class Day02Tests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void TestPuzzle1(string input, int expected)
    {
        var result = new Day02.Puzzle1().Solve(input);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void TestPuzzle2(string input, int expected)
    {
        var result = new Day02.Puzzle2().Solve(input);
        Assert.Equal(expected, result);
    }
}

