public class Solution
{
    public int NumberOfAlternatingGroups(int[] colors, int k)
    {
        var res = 0;

        for (int i = 1, j = 0; i < colors.Length + k - 1; i++)
        {
            var pre = colors[(i - 1) % colors.Length];
            var cur = colors[(i) % colors.Length];

            if (cur == pre)
                j = i;

            if (i - j + 1 >= k)
                res += 1;
        }

        return res;
    }
}