public class Solution
{
    int max = 0;
    int min = 0;

    public int MaxAbsoluteSum(int[] nums) =>
        nums.Max(num => Math.Max(
            max = Math.Max(+num, max + num),
            min = Math.Max(-num, min - num)));
}