public class Solution
{
    int prev = 0;
    long len = 0;

    public long GetDescentPeriods(int[] prices) =>
        prices.Sum(price => prev == (prev = price) + 1 ? len += 1 : len = 1);
}