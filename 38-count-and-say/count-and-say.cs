public class Solution
{
    const int MaxN = 30;

    public string CountAndSay(int n) =>
        cache.TryGetValue(n, out var result) ?
            result : throw new("Invalid input");

    static Dictionary<int, string> cache = new(MaxN);

    static Solution()
    {
        cache[1] = "1";

        for (var i = 2; i <= MaxN; i++)
            cache[i] = RLE(cache[i - 1]);
    }

    static string RLE(string s)
    {
        var buf = new StringBuilder();

        for (int start = 0, i = 0; i <= s.Length; i++)
        {
            if (i == s.Length || s[start] != s[i])
            {
                buf.Append(i - start);
                buf.Append(s[start]);
                start = i;
            }
        }

        return buf.ToString();
    }
}