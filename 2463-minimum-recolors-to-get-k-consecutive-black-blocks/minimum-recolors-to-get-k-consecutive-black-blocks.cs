public class Solution
{
    public int MinimumRecolors(string blocks, int k)
    {
        var max = 0;
        var cur = 0;

        for (var i = 0; i < blocks.Length; i++)
        {
            if (blocks[i] == 'B')
                cur += 1;

            if (i - k >= 0 && blocks[i - k] == 'B')
                cur -= 1;

            if (i + 1 >= k)
                max = Math.Max(max, cur);
        }

        return k - max;
    }
}