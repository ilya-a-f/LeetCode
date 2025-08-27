public class Solution
{
    public int MaxCoins(int[] piles)
    {
        Array.Sort(piles);
        var totalCoins = 0;
        var end = piles.Length * 2 / 3;

        for (var i = 2; i <= end; i += 2)
            totalCoins += piles[^i];

        return totalCoins;
    }
}