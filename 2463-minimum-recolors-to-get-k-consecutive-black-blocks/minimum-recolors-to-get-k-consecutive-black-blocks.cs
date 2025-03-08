public class Solution
{
    public int MinimumRecolors(string blocks, int k)
    {
        var max = 0;
        var cur = 0;
        
        for (var i = 0; i < blocks.Length; i++)
        {
            cur += blocks[i] == 'B' ? 1 : 0;

            if (i - k >= 0)
                cur -= blocks[i - k] == 'B' ? 1 : 0;
            
            if (i + 1 >= k)
                max = Math.Max(max, cur);
        }

        return k - max;
    }
}