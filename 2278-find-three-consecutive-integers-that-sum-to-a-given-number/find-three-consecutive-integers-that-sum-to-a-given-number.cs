public class Solution
{
    public long[] SumOfThree(long num)
    {
        var f = num / 3;
        if (3 * f == num)
            return [f - 1, f , f + 1];
        else
            return [];        
    }
}