public class Solution
{
    public int[] ConcatWithReverse(int[] nums) =>
        nums.Concat(nums.Reverse()).ToArray();
}