public class Solution
{
    public bool IsMiddleElementUnique(int[] nums)
    {
        var middle = nums.Length / 2;

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == middle)
                continue;

            if (nums[i] == nums[middle])
                return false;
        }

        return true;
    }
}