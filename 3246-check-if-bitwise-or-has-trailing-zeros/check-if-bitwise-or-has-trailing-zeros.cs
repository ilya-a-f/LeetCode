public class Solution
{
    public bool HasTrailingZeros(int[] nums) =>
        2 <= nums.Count(num => (num & 1) == 0);
}