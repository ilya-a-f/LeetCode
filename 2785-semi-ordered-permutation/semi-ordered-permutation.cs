public class Solution
{
    public int SemiOrderedPermutation(int[] nums) =>
        (Array.IndexOf(nums, 1), Array.IndexOf(nums, nums.Length)) switch
        {
            (var i1, var i2) when i1 < i2 => i1 - i2 + nums.Length - 1,
            (var i1, var i2) when i1 > i2 => i1 - i2 + nums.Length - 2,
        };
}