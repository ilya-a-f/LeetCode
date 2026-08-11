public class Solution
{
    public int StoneGameII(int[] piles)
    {
        var cache = new Dictionary<(int, int), int>();
        var balance = Balance(pile: 0, m: 1);
        return (piles.Sum() + balance) / 2;

        int Balance(int pile, int m)
        {
            if (pile == piles.Length)
                return 0;

            var key = (pile, m);
            var result = cache.GetValueOrDefault(key, int.MinValue);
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

            return cache[key] = result;
        }
    }
}