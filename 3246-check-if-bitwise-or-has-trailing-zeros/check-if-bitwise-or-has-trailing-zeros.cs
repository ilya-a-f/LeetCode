public class Solution
{
    public bool HasTrailingZeros(int[] nums) =>
        nums.Count(num => (num & 1) == 0) >= 2;
}