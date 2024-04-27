public class Solution
{
    public int MinimumRightShifts(IList<int> nums)
    {
        var shifts = 0;

        for (var i = 1; i <= nums.Count; i++)
        {
            if (nums[i - 1] > nums[(i % nums.Count)])
            {
                if (shifts != 0)
                    return -1;
                else
                    shifts = nums.Count - i;
            }
        }

        return shifts;
    }
}