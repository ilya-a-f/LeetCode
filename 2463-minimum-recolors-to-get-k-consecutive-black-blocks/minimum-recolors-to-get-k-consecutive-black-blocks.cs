public class Solution
{
    public int MinimumRecolors(string blocks, int k)
    {
        var maxBlack = 0;
        var curBlack = 0;

        for (var i = 0; i < blocks.Length; i++)
        {
            if (blocks[i] == 'B')
                curBlack += 1;

            if (i - k >= 0 && blocks[i - k] == 'B')
                curBlack -= 1;

            if (i + 1 >= k)
                maxBlack = Math.Max(maxBlack, curBlack);
        }

        return k - maxBlack;
    }
}