public class Solution
{
    public int StoneGameII(int[] piles)
    {
        var n = piles.Length;
        var cache = new int[n + 1, n + 1];

        for (var pile = n; pile >= 0; pile--)
        {
            for (var m = 1; m <= n; m++)
            {
                if (pile == n)
                    cache[pile, m] = 0;
                else
                    cache[pile, m] = int.MinValue;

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
        }

        return (piles.Sum() + cache[0, 1]) / 2;
    }
}