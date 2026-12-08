using Library.Base;

namespace Library;

/// <summary>
/// https://adventofcode.com/2026/day/2
/// </summary>
public class Day2 : IPuzzle
{
    private readonly static char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];

    private readonly static char[] waypointsByDistance = [waypoints[0], .. waypoints.Skip(1).Reverse()];

    public Solution Solve(string inputPath)
    {
        var input = File.ReadAllText(inputPath);

        return new()
        {
            Part1 = SolvePart(input),
            Part2 = SolvePart(input.OrderBy(x => waypointsByDistance.IndexOf(x))),
        };
    }

    private static int SolvePart(IEnumerable<char> input)
    {
        var waypointIndex = 0;
        var result = 0;

        foreach (var character in input)
        {
            if (!waypoints.Contains(character))
            {
                continue;
            }

            do
            {
                waypointIndex = (waypointIndex + 1) % waypoints.Length;
                result++;
            }
            while (character != waypoints[waypointIndex]);
        }

        return result;
    }
}
