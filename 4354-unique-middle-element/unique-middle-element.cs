public class Solution
{
    public bool IsMiddleElementUnique(int[] nums)
    {
        var middle = nums[nums.Length / 2];

        for (var i = 0; i < nums.Length; i++)
        {
            if (i != nums.Length / 2 && nums[i] == middle)
                return false;
        }

        return true;
    }
}