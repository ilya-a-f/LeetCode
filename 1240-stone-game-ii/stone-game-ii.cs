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

        var balance = Balance(pile: 0, m: 1);
        return (piles.Sum() + balance) / 2;

        int Balance(int pile, int m)
        {
            var result = cache[pile, m];
            if (result != int.MinValue)
                return result;

            var taken = 0;
            var restPiles = piles.Length - pile;
            var canTake = Math.Min(2 * m, restPiles);

            for (var x = 1; x <= canTake; x++)
            {
                var nextM = Math.Max(m, x);
                taken += piles[pile + x - 1];
                var balance = Balance(pile + x, nextM);
                result = Math.Max(result, taken - balance);
            }

            return cache[pile, m] = result;
        }
    }
}