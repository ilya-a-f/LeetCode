public class Solution
{
    public bool Check(int[] nums)
    {
        var count = 0;
        var prev = nums[^1];

        foreach (var curr in nums)
        {
            if (prev > curr && ++count >= 2)
                return false;

            prev = curr;
        }

        return true;
    }
}