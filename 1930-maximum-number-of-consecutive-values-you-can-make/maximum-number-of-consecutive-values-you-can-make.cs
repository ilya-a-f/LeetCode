public class Solution
{
    public int GetMaximumConsecutive(int[] coins)
    {
        Array.Sort(coins);

        var nextValue = 1;

        foreach (var coin in coins)
        {
            if (coin <= nextValue)
                nextValue += coin;
            else
                break;
        }

        return nextValue;
    }
}