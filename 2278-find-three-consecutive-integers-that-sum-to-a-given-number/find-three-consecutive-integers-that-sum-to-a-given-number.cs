public class Solution
{
    public long[] SumOfThree(long num)
    {
        var f = num / 3;
        return (3 * f == num) ? [f - 1, f, f + 1] : [];
    }
}