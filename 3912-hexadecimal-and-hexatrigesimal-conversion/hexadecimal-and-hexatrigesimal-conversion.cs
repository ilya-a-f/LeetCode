public class Solution
{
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

    public string ConcatHex36(int n) =>
        ConvertToBase(n * n, 16) +
        ConvertToBase(n * n * n, 36);

    public string ConvertToBase(int num, int @base)
    {
        if (num == 0)
            return alphabet[0].ToString();
        else if (num < 0)
            throw new Exception("Invalid input");

        var digits = (int)Math.Log(num, @base) + 1;
        Span<char> buf = stackalloc char[digits];

        for (var i = 1; i <= digits; i++)
        {
            var rem = num % @base;
            var digit = alphabet[rem];
            buf[^i] = digit;
            num /= @base;
        }

        return new string(buf);
    }
}