namespace AdventOfCode2026;

public interface IOperation
{
    string Execute(string input);
}

public class Append(int x) : IOperation
{
    public string Execute(string input)
    {
        return (input + x.ToString()).TrimStart('0');
    }
}

public class Multiplication(int x) : IOperation
{
    public string Execute(string input)
    {
        return (int.Parse(input) * x).ToString();
    }
}

public class Division(int x) : IOperation
{
    public string Execute(string input)
    {
        return (int.Parse(input) / x).ToString();
    }
}

public class Replace(int x, int y) : IOperation
{
    public string Execute(string input)
    {
        return input.Replace(x.ToString(), y.ToString());
    }
}

public class Octal : IOperation
{
    public string Execute(string input)
    {
        return Convert.ToString(int.Parse(input), 8);
    }
}

public class Backspace : IOperation
{
    public string Execute(string input)
    {
        return input.Length <= 1 ? "0" : input[..^1];
    }
}
