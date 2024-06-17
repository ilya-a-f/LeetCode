public class Solution
{
    public int GetMaximumConsecutive(int[] coins)
    {
        var nextValue = 1;

        foreach (var coin in coins.Order())
        {
            if (coin <= nextValue)
                nextValue += coin;
            else
                break;
        }

        return nextValue;
    }
}