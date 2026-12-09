using System.Globalization;
using System.Text;

namespace AdventOfCode2026;

public sealed class Day08
{
    private const string DefaultInputPath = "Day08/Day08.in";
    private const long Part2StartOffset = 100000000000000L;

    public string SolvePart1(string inputPath = DefaultInputPath)
    {
        var (seed, start, length) = ReadInput(inputPath);
        var startIndex = checked((int)(start - 1));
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

    public string SolvePart2(string inputPath = DefaultInputPath)
    {
        var (seed, start, length) = ReadInput(inputPath);
        var startIndex = checked(start + Part2StartOffset - 1);
        return ReadPassword(seed, startIndex, length);
    }

    private static string ReadPassword(string seed, long startIndex, int length)
    {
        var password = new char[length];
        for (var offset = 0; offset < password.Length; offset++)
        {
            var index = checked(startIndex + offset);
            while (index >= seed.Length)
            {
                var appendedPosition = index - seed.Length + 1;
                var step = (long)Math.Ceiling((Math.Sqrt(1 + 8.0 * appendedPosition) - 1) / 2);

                // Correct rounding at the boundary between two appended blocks.
                while (Triangular(step - 1) >= appendedPosition)
                {
                    step--;
                }

                while (Triangular(step) < appendedPosition)
                {
                    step++;
                }

                var lengthBefore = seed.Length + (long)Triangular(step - 1);
                var blockOffset = index - lengthBefore;
                index = 2 * step - 2 - blockOffset;
            }

            password[offset] = seed[(int)index];
        }

        return new string(password);

        static Int128 Triangular(long step) => (Int128)step * (step + 1) / 2;
    }

    private static (string Seed, long Start, int Length) ReadInput(string inputPath)
    {
        var lines = File.ReadAllLines(inputPath);
        var seed = lines[0]["Seed: ".Length..];
        var start = long.Parse(lines[1]["Password start: ".Length..], CultureInfo.InvariantCulture);
        var length = int.Parse(lines[2]["Password length: ".Length..], CultureInfo.InvariantCulture);
        return (seed, start, length);
    }
}
