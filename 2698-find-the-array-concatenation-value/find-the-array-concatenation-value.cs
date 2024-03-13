public class Solution
{
    public long FindTheArrayConcVal(ReadOnlySpan<int> nums)    
    {
        return nums switch
        {
            [] => 0,
            [var a] => a,
            [var a, .., var b] =>
                a * (long)Math.Pow(10, (int)(Math.Log10(b) + 1)) + b + FindTheArrayConcVal(nums[1..^1]),
        };
    }
}