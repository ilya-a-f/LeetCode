public class Solution
{
    public int MaxCoins(int[] piles)
    {
        var coins = 0;
        Array.Sort(piles);
        var max = piles.Length * 2 / 3;

        for (var i = 2; i <= max; i += 2)
            coins += piles[^i];

        return coins;
    }
}