public class Solution
{
    public int StoneGameII(int[] piles)
    {
        var cache = new Dictionary<(int, int), (int, int)>();
        return MaxStones(pile: 0, m: 1).AliceStones;

        (int AliceStones, int BobStones) MaxStones(int pile, int m)
        {
            if (pile == piles.Length)
                return (0, 0);

            var key = (pile, m);
            if (cache.TryGetValue(key, out var result))
                return result;

            var restPiles = piles.Length - pile;
            var canTake = Math.Min(2 * m, restPiles);
            var (curAlice, maxAlice, maxBob) = (0, 0, 0);

            for (var x = 1; x <= canTake; x++)
            {
                var nextM = Math.Max(m, x);
                curAlice += piles[pile + x - 1];
                var (restBob, restAlice) = MaxStones(pile + x, nextM);

                if (maxAlice < curAlice + restAlice)
                {
                    maxAlice = curAlice + restAlice;
                    maxBob = restBob;
                }
            }

            return cache[key] = (maxAlice, maxBob);
        }
    }
}