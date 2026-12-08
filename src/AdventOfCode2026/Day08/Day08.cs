using System.Globalization;
using System.Text;

namespace AdventOfCode2026;

public sealed class Day08
{
    private const string DefaultInputPath = "Day08/Day08.in";

    public string SolvePart1(string inputPath = DefaultInputPath)
    {
        var lines = File.ReadAllLines(inputPath);
        var seed = lines[0]["Seed: ".Length..];
        var startIndex = int.Parse(lines[1]["Password start: ".Length..], CultureInfo.InvariantCulture) - 1;
        var length = int.Parse(lines[2]["Password length: ".Length..], CultureInfo.InvariantCulture);
        var requiredLength = startIndex + length;
        var password = new StringBuilder(seed, Math.Max(seed.Length, requiredLength));

        for (var step = 1; password.Length < requiredLength; step++)
        {
            var firstIndex = step - 1;
            var lastIndex = firstIndex + step - 1;
            for (var index = lastIndex; index >= firstIndex; index--)
            {
                password.Append(password[index]);
            }
        }

        return password.ToString(startIndex, length);
    }
}
