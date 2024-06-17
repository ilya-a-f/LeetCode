public class Solution
{
    public int GetMaximumConsecutive(int[] coins, int nextValue = 1) => coins
        .Order()
        .TakeWhile(coin => coin <= nextValue)
        .Select(coin => nextValue += coin)
        .LastOrDefault(1);
}