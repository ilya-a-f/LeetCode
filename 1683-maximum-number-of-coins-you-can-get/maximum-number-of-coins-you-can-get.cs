public class Solution
{
    public int MaxCoins(int[] piles)
    {
        var coins = 0;
        Array.Sort(piles);
        Array.Reverse(piles);

        for (var i = 1; i < piles.Length * 2 / 3; i += 2)
            coins += piles[i];

        return coins;
    }
}