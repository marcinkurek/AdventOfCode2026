using Library.Base;
using System.Text.RegularExpressions;

namespace Library;

/// <summary>
/// https://adventofcode.com/2026/day/5
/// </summary>
public class Day5 : IPuzzle
{
    public Solution Solve(string inputPath)
    {
        var input = File.ReadAllText(inputPath);

        return new()
        {
            Part1 = SolvePart(input),
            Part2 = 0, // TODO
        };
    }

    private static int SolvePart(string input)
    {
        var buttons = input.Split(' ', StringSplitOptions.TrimEntries);
        var numbers = new List<int>();

        for (var i = 0; i < buttons.Length; i++)
        {
            for (var j = 0; j < buttons.Length; j++)
            {
                for (var k = 0; k < buttons.Length; k++)
                {
                    var number = 0;

                    number = PressButton(number, buttons[i]);
                    number = PressButton(number, buttons[j]);
                    number = PressButton(number, buttons[k]);

                    numbers.Add(number);
                }
            }
        }

        return numbers.Distinct().Sum();
    }

    private static int PressButton(int number, string button)
    {
        return button switch
        {
            var x when Regex.Match(x, @"^\[(\d)\]$")       is { Success: true } match => number * 10 + int.Parse(match.Groups[1].Value),
            var x when Regex.Match(x, @"^\[\*(\d)\]$")     is { Success: true } match => number * int.Parse(match.Groups[1].Value),
            var x when Regex.Match(x, @"^\[\/(\d)\]$")     is { Success: true } match => number / int.Parse(match.Groups[1].Value),
            var x when Regex.Match(x, @"^\[(\d)->(\d)\]$") is { Success: true } match => int.Parse(number.ToString().Replace(match.Groups[1].Value, match.Groups[2].Value)),
            "[oct]"                                                                   => int.Parse(Convert.ToString(number, 8)),
            "[bksp]"                                                                  => number / 10,
            _                                                                         => throw new Exception()
        };
    }
}
