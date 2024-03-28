public class Solution
{
    public int SemiOrderedPermutation(int[] nums) =>
    (
        Array.IndexOf(nums, 1),
        Array.IndexOf(nums, nums.Length)
    )
    switch
    {
        (var x, var y) when x < y => x + (nums.Length - y - 1),
        (var x, var y) when x > y => x + (nums.Length - y - 2),
    };
}