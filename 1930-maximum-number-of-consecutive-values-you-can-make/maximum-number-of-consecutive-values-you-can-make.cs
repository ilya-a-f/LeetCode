public class Solution
{
    public int GetMaximumConsecutive(int[] coins, int canMake = 1) => coins
        .Order()
        .TakeWhile(coin => coin <= canMake)
        .Select(coin => canMake += coin)
        .LastOrDefault(1);
}