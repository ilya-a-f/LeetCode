public class Solution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var dict = Enumerable
            .Range(0, nums.Length)
            .ToDictionary(i => nums[i]);

        Array.ForEach(operations, op =>
        {
            dict.Remove(op[0], out var i);
            dict.Add(nums[i] = op[1], i);
        });

        return nums;
    }
}