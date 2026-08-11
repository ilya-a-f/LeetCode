public class Solution
{
    public bool StoneGame(int[] piles)
    {
        var n = piles.Length;
        var cache = new int[n][];

        for (var left = n - 1; left >= 0; left--)
        {
            cache[left] = new int[n];
            Array.Fill(cache[left], int.MinValue);

            for (var right = left; right < n; right++)
            {
                if (left != right)
                {
                    var op1 = piles[left] - cache[left + 1][right];
                    var op2 = piles[right] - cache[left][right - 1];
                    cache[left][right] = Math.Max(op1, op2);
                }
                else
                {
                    cache[left][right] = piles[left];
                }
            }
        }

        return int.IsPositive(cache[0][^1]);
    }
}