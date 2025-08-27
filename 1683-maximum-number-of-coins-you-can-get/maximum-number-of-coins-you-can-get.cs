public class Solution
{
    public int MaxCoins(int[] piles)
    {
        var coins = 0;
        Array.Sort(piles);
        Array.Reverse(piles);
        var n = piles.Length * 2 / 3;

        for (var i = 1; i <= n; i += 2)
            coins += piles[i];

        return coins;
    }
}