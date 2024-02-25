public class Solution
{
    public bool IsMonotonic(int[] nums)
    {
        var inc = true;
        var dec = true;

        for (var i = 1; i < nums.Length - 1; i++)
        {
            inc &= nums[i - 1] <= nums[i] && nums[i] <= nums[i+1];
            dec &= nums[i - 1] >= nums[i] && nums[i] >= nums[i+1];
        }

        return inc || dec;
    }
}