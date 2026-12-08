using Library.Base;

namespace Library;

/// <summary>
/// https://adventofcode.com/2026/day/3
/// </summary>
public class Day3 : IPuzzle
{
    public Solution Solve(string inputPath)
    {
        var input = File.ReadAllLines(inputPath);

        return new()
        {
            Part1 = SolvePart(input, includeRotated: false),
            Part2 = SolvePart(input, includeRotated: true),
        };
    }

    private static int SolvePart(string[] input, bool includeRotated)
    {
        var inputWidth = input[0].Length;
        var inputHeight = input.Length;

        var result = 0;

        for (var topLeftY = 0; topLeftY < inputHeight; topLeftY++)
        {
            for (var topLeftX = 0; topLeftX < inputWidth; topLeftX++)
            {
                for (var length = 1; topLeftX + length < inputWidth && topLeftY + length < inputHeight; length++)
                {
                    for (var rotation = 0; rotation < length; rotation++)
                    {
                        if (rotation != 0 && !includeRotated)
                        {
                            break;
                        }

                        var points = new[]
                        {
                            input[topLeftX + rotation         ][topLeftY                    ], // Top left
                            input[topLeftX + length           ][topLeftY + rotation         ], // Top right
                            input[topLeftX + length - rotation][topLeftY + length           ], // Bottom right
                            input[topLeftX                    ][topLeftY + length - rotation], // Bottom left
                        };

                        if (points.All(x => x == '#'))
                        {
                            result++;
                        }
                    }
                }
            }
        }

        return result;
    }
}
