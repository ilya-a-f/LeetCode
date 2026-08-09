public class Solution
{
    public int StoneGameII(int[] piles)
    {
        var cache = new Dictionary<(int, int), (int, int)>();
        return MaxStones(pile: 0, m: 1).Alice;

        (int Alice, int Bob) MaxStones(int pile, int m)
        {
            var restPiles = piles.Length - pile;
            if (restPiles == 0)
                return (0, 0);

            var key = (pile, m);
            if (cache.TryGetValue(key, out var result))
                return result;

            var sum = 0;
            var (maxAlice, maxBob) = (0, 0);
            var canTake = Math.Min(2 * m, restPiles);

            for (var x = 1; x <= canTake; x++)
            {
                sum += piles[pile + x - 1];
                var nextM = Math.Max(m, x);
                var (restBob, restAlice) = MaxStones(pile + x, nextM);

                if (maxAlice < sum + restAlice)
                {
                    maxAlice = sum + restAlice;
                    maxBob = restBob;
                }
            }

            return cache[key] = (maxAlice, maxBob);
        }
    }
}