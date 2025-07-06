public class Solution
{
    static List<char> alphabet = new();

    static Solution()
    {
        for (var i = '0'; i <= '9'; i++)
            alphabet.Add(i);
        
        for (var j = 'A'; j <= 'Z'; j++)
            alphabet.Add(j);
    }

    public string ConcatHex36(int n) =>
        ConvertToBase(n * n, 16) + ConvertToBase(n * n * n, 36);

    public string ConvertToBase(int num, int @base)
    {
        if (num == 0)
            return $"{alphabet[0]}";

        var digits = (int)Math.Log(num, @base) + 1;
        Span<char> buffer = stackalloc char[digits];

        for (var i = 1; i <= digits; i++)
        {
            var rem = num % @base;
            var digit = alphabet[rem];
            buffer[^i] = digit;
            num /= @base;
        }

        return new string(buffer);
    }
}