public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;

        for (var i = nums.Length - 1; i > 0; i--)
        {
            if (nums[i - 1] != nums[i])
            {
                result += 1;
            }
        }

        return result;
    }
}