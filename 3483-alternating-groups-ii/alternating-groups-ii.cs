public class Solution
{
    public int NumberOfAlternatingGroups(int[] colors, int k)
    {
        var result = 0;

        for (int i = 1, len = 1; i < colors.Length + k - 1; i++)
        {
            var pre = colors[(i - 1) % colors.Length];
            var cur = colors[(i) % colors.Length];
            len = cur != pre ? len + 1 : 1;
            result += len >= k ? 1 : 0;
        }

        return result;
    }
}