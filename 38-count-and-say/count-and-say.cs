public class Solution
{
    static Dictionary<int, string> cache = new();

    static Solution()
    {
        var str = cache[1] = "1";

        for (var i = 2; i <= 30; i++)
            cache[i] = Rle(cache[i - 1]);
    }

    static string Rle(string str)
    {
        var buf = new StringBuilder();
        var start = 0;

        for (var i = 1; i <= str.Length; i++)
        {
            if (i == str.Length || str[start] != str[i])
            {
                buf.Append($"{i - start}{str[start]}");
                start = i;
            }
        }

        return buf.ToString();
    }

    public string CountAndSay(int n) => cache[n];
}