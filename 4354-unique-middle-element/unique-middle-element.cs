public class Solution
{
    public bool IsMiddleElementUnique(int[] nums)
    {
        var mid = nums.Length / 2;

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == mid)
                continue;

            if (nums[i] == nums[mid])
                return false;
        }

        return true;
    }
}