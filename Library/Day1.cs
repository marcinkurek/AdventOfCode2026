using Library.Base;

namespace Library;

public class Day1 : IPuzzle
{
    public Solution Solve(string inputPath)
    {
        var input = File.ReadAllLines(inputPath);
        var inputGroups = input.GroupBy(x => x);

        return new()
        {
            Part1 = SolvePart(inputGroups.OrderByDescending(x => x.Count())),
            Part2 = SolvePart(inputGroups.OrderBy(x => x.Count())),
        };
    }

    private static int SolvePart(IEnumerable<IGrouping<string, string>> inputGroups)
    {
        return inputGroups
            .Take(3)
            .Select(x => int.Parse(x.Key))
            .Aggregate((x, y) => x * y);
    }
}
