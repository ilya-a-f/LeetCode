public class Solution
{
    public int GetMaximumConsecutive(int[] coins)
    {
        var nextValue = 1;
        Array.Sort(coins);

        foreach (var coin in coins)
        {
            if (coin > nextValue)
                break;

            nextValue += coin;
        }

        return nextValue;
    }
}