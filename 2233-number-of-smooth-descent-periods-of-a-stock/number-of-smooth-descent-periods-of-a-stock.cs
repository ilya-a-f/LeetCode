public class Solution
{
    public long GetDescentPeriods(int[] prices)
    {
        var prev = 0;
        var length = 0L;
        return prices.Sum(price => prev - (prev = price) == 1 ? length += 1 : length = 1);
    }
}