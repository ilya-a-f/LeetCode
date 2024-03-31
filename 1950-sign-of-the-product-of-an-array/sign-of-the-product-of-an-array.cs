public class Solution
{
    public int ArraySign(int[] nums) => nums
        .Aggregate(1, (a, n) => n switch
        {
            0 => 0,
            > 0 => a,
            < 0 => -a,
        });
}