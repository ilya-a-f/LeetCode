public class Solution
{
    public string ConcatHex36(int n) =>
            (n * n).ToBase(16) +
        (n * n * n).ToBase(36);
}

public static class Extensions
{
    public static string ToBase(this int num, int @base)
    {
        if (num == 0)
            return alphabet[0].ToString();
        else if (num < 0)
            throw new Exception("Invalid input");

        var digits = (int)Math.Log(num, @base) + 1;
        Span<char> buffer = stackalloc char[digits];

        for (var i = 1; i <= digits; i++)
        {
            (num, var rem) = int.DivRem(num, @base);
            buffer[^i] = alphabet[rem];
        }

        return new string(buffer);
    }

    static char[] alphabet = CreateAlphabet();

    static char[] CreateAlphabet()
    {
        var chars = new List<char>();

        for (var i = '0'; i <= '9'; i++)
            chars.Add(i);

        for (var j = 'A'; j <= 'Z'; j++)
            chars.Add(j);

        return chars.ToArray();
    }
}