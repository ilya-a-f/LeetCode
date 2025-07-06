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
        var buf = new List<char>();

        while (num > 0)
        {
            var rem = num % @base;
            var digit = alphabet[rem];
            buf.Add(digit);
            num /= @base;
        }

        if (buf.Count == 0)
            buf.Add(alphabet[0]);

        buf.Reverse();
        return string.Concat(buf);
    }
}