public class Solution
{
    public bool StoneGame(int[] piles)
    {
        var cache = new Dictionary<(int, int), int>();
        return Balance(0, piles.Length - 1) > 0;

        int Balance(int left, int right)
        {
            if (left == right)
                return piles[left];

            var key = (left, right);
            if (cache.TryGetValue(key, out var balance))
                return balance;

            var op1 = -Balance(left + 1, right) + piles[left];
            var op2 = -Balance(left, right - 1) + piles[right];
            return cache[key] = Math.Max(op1, op2);
        }
    }
}