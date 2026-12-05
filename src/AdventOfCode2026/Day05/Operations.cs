namespace AdventOfCode2026;

public interface IOperation
{
    int Execute(int input);
}

public class Append(int x) : IOperation
{
    public int Execute(int input)
    {
        return input * 10 + x;
    }
}

public class Multiplication(int x) : IOperation
{
    public int Execute(int input)
    {
        return input * x;
    }
}

public class Division(int x) : IOperation
{
    public int Execute(int input)
    {
        return input / x;
    }
}

public class Replace(int x, int y) : IOperation
{
    public int Execute(int input)
    {
        int result = 0;
        int place = 1;
        do
        {
            var digit = input % 10;
            digit = digit == x ? y : digit;
            result += digit * place;
            place *= 10;
            input /= 10;
        } while (input > 0);

        return result;
    }
}

public class Octal : IOperation
{
    public int Execute(int input)
    {
        int result = 0;
        int place = 1;
        do
        {
            var digit = input % 8;
            result += digit * place;
            place *= 10;
            input /= 8;
        } while (input > 0);

        return result;
    }
}

public class Backspace : IOperation
{
    public int Execute(int input)
    {
        return input / 10;
    }
}
