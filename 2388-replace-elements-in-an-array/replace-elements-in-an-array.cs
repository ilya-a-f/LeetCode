public class Solution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var dict = Enumerable
            .Range(0, nums.Length)
            .ToDictionary(i => nums[i]);

        foreach (var op in operations)
        {
            dict.Remove(op[0], out var i);
            dict[op[1]] = i;
            nums[i] = op[1];
        }

        return nums;
    }
}