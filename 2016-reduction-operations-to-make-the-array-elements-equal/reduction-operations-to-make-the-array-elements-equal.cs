public class Solution
{
    public int ReductionOperations(int[] nums)
    {
        var steps = 0;
        var result = 0;
        Array.Sort(nums);

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i - 1] != nums[i])
                steps += 1;

            result += steps;
        }

        return result;
    }
}