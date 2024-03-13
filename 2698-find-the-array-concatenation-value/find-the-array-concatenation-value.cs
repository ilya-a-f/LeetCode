public class Solution
{
    public long FindTheArrayConcVal(ReadOnlySpan<int> nums) => nums switch
    {
        [] => 0,
        [var x] => x,
        [var x, .., var y] =>
            x * (long)Math.Pow(10, (int)Math.Log10(y) + 1) + y +
            FindTheArrayConcVal(nums[1..^1]),
    };
}