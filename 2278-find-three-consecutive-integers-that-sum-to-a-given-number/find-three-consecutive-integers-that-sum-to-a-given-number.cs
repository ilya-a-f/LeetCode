public class Solution
{
    public long[] SumOfThree(long num)
    {
        var f = num / 3 - 1;
        if (3 * f == num - 3)
            return [f, f + 1, f + 2];
        else
            return [];        
    }
}