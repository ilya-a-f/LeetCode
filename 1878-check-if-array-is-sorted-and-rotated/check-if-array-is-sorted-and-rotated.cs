public class Solution
{
    public bool Check(int[] nums)
    {
        var count = 0;
        var len = nums.Length;

        for (var i = 0; i < len; i++)
        {
            if (nums[i % len] > nums[(i + 1) % len])
            {
                count++;
            }
        }

        return count == 0 || count == 1;
    }
}