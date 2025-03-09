public class Solution
{
    public int NumberOfAlternatingGroups(int[] colors, int k)
    {
        var res = 0;
        var cur = 1;
        var len = colors.Length;

        for (var i = 1; i < colors.Length + k - 1; i++)
        {
            var c = colors[i % len];
            var p = colors[(i - 1) % len];
            cur = c != p ? cur + 1 : 1;
            res += cur >= k ? 1 : 0;
        }

        return res;
    }
}