public class Solution
{
    public bool StoneGame(int[] piles)
    {
        var cache = InitCache(piles.Length);
        var balance = Balance(0, piles.Length - 1);
        return int.IsPositive(balance);

        int Balance(int left, int right)
        {
            if (cache[left][right] != int.MinValue)
                return cache[left][right];

            if (left == right)
                return cache[left][right] = piles[left];

            var op1 = -Balance(left + 1, right) + piles[left];
            var op2 = -Balance(left, right - 1) + piles[right];
            return cache[left][right] = Math.Max(op1, op2);
        }

        static int[][] InitCache(int n)
        {
            var cache = new int[n][];

            for (var i = 0; i < n; i++)
            {
                cache[i] = new int[n];
                Array.Fill(cache[i], int.MinValue);
            }

            return cache;
        }
    }
}