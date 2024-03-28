public class Solution
{
    public int SemiOrderedPermutation(int[] nums)
    {
        var n = nums.Length;
        var i1 = Array.IndexOf(nums, 1);
        var i2 = Array.IndexOf(nums, n);
        return i1 + (nums.Length - i2 - 1) - (i2 < i1 ? 1 : 0);
    }
}