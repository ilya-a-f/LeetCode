public class Solution
{
    const int MaxN = 30;

    static Dictionary<int, string> cache = new(MaxN);

    static Solution()
    {
        for (var i = 1; i <= MaxN; i++)
        {
            cache[i] = i switch
            {
                1 => "1",
                _ => RLE(cache[i - 1]),
            };
        }
    }

    static string RLE(string str)
    {
        var buf = new StringBuilder();

        for (int start = 0, i = 0; i <= str.Length; i++)
        {
            if (i == str.Length || str[start] != str[i])
            {
                buf.Append(i - start);
                buf.Append(str[start]);
                start = i;
            }
        }

        return buf.ToString();
    }

    public string CountAndSay(int n) =>
        cache.TryGetValue(n, out var result) ?
            result : throw new("Invalid input");
}