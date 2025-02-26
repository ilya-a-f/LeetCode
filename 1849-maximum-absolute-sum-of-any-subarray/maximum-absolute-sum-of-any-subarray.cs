public class Solution
{
    public int MaxAbsoluteSum(int[] nums, int max = 0, int min = 0) =>
        nums.Max(num =>
            Math.Max(
                max = Math.Max(+num, max + num),
                min = Math.Max(-num, min - num)
            )
        );
}