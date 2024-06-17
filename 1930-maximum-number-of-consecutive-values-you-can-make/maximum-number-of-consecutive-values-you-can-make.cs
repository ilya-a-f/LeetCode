public class Solution
{
    public int GetMaximumConsecutive(int[] coins)
    {
        Array.Sort(coins);

        var index = 0;
        var canMake = 0;

        while (index < coins.Length && coins[index] <= canMake + 1)
            canMake += coins[index++];

        return canMake + 1;
    }
}