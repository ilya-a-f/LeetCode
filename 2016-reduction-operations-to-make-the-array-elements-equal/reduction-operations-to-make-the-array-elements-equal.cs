public class Solution
{
    public int ReductionOperations(int[] nums)
    {
        var result = 0;
        Array.Sort(nums);
        Array.Reverse(nums);

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i - 1] != nums[i])
                result += i;
        }

        return result;
    }
}