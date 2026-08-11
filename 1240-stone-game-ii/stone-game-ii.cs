public class Solution
{
    public int StoneGameII(int[] piles)
    {
        var n = piles.Length;
        var cache = new int[n + 1, n + 1];

        for (var i = 0; i <= n; i++)
        for (var j = 0; j <= n; j++)
        {
            if (i == n)
                cache[i, j] = 0;
            else
                cache[i, j] = int.MinValue;
        }

        for (var pile = n - 1; pile >= 0; pile--)
        for (var m = 1; m <= n; m++)
        {
            var taken = 0;
            var restPiles = piles.Length - pile;
            var canTake = Math.Min(2 * m, restPiles);

            for (var x = 1; x <= canTake; x++)
            {
                var nextM = Math.Max(m, x);
                taken += piles[pile + x - 1];
                var balance = cache[pile + x, nextM];
                cache[pile, m] = Math.Max(cache[pile, m], taken - balance);
            }
        }

        return (piles.Sum() + cache[0, 1]) / 2;
    }
}