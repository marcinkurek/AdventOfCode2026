using Library.Base;

namespace Library;

/// <summary>
/// https://adventofcode.com/2026/day/4
/// </summary>
public class Day4 : IPuzzle
{
    public Solution Solve(string inputPath)
    {
        var input = File.ReadAllLines(inputPath);

        return new()
        {
            Part1 = SolvePart(input),
            Part2 = SolvePart([string.Concat(input)]),
        };
    }

    private static int SolvePart(string[] input)
    {
        int result = 0;

        foreach (var line in input)
        {
            int instructionsLength;

            for (instructionsLength = 1; instructionsLength < line.Length; instructionsLength++)
            {
                var instructions = Enumerable.Repeat('?', instructionsLength).ToArray();
                var instructionsBreak = true;

                for (var lineIndex = 0; lineIndex < line.Length; lineIndex++)
                {
                    if (line[lineIndex] == '?')
                    {
                        continue;
                    }

                    if (instructions[lineIndex % instructionsLength] == '?')
                    {
                        instructions[lineIndex % instructionsLength] = line[lineIndex];
                    }

                    if (instructions[lineIndex % instructionsLength] != line[lineIndex])
                    {
                        instructionsBreak = false;
                    }
                }

                if (instructionsBreak)
                {
                    break;
                }
            }

            result += instructionsLength;
        }

        return result;
    }
}
