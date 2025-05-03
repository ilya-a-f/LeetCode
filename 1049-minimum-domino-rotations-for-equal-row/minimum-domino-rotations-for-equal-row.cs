public class Solution
{
    public int MinDominoRotations(int[] tops, int[] bottoms)
    {
        var n = tops.Length;
        var result = Math.Min(TryValue(tops[0]), TryValue(bottoms[0]));
        return result != int.MaxValue ? result : -1;

        int TryValue(int val)
        {
            var top = 0;
            var bottom = 0;

            for (var i = 0; i < n; i++)
            {
                if (tops[i] == val)
                    top += 1;

                if (bottoms[i] == val)
                    bottom += 1;
                
                if (tops[i] != val && bottoms[i] != val)
                    return int.MaxValue;
            }

            return Math.Min(n - top, n - bottom);
        }
    }
}