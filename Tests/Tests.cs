using Library;
using Library.Base;

namespace Tests;

public class Tests
{
    [Theory]
    [InlineData(typeof(Day1))]
    [InlineData(typeof(Day2))]
    [InlineData(typeof(Day3))]
    [InlineData(typeof(Day4))]
    [InlineData(typeof(Day5))]
    public void Test(Type puzzleType)
    {
        var puzzle = (IPuzzle)Activator.CreateInstance(puzzleType)!;

        var expected = new Solution()
        {
            Part1 = int.Parse(File.ReadAllText(@$"{puzzleType.Name}\expected-part1.txt")),
            Part2 = int.Parse(File.ReadAllText(@$"{puzzleType.Name}\expected-part2.txt")),
        };

        var actual = puzzle.Solve(@$"{puzzleType.Name}\input.txt");

        Assert.Equal(expected.Part1, actual.Part1);
        Assert.Equal(expected.Part2, actual.Part2);
    }
}
