public class Solution
{
    public int DominantIndex(int[] nums)
    {
        var index = Enumerable.Range(0, nums.Length).MaxBy(i => nums[i]);
        return nums.All(num => num == nums[index] || num * 2 <= nums[index]) ? index : -1;
    }
}