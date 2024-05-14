public class Solution
{
    public bool CanBeIncreasing(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
            if (IsIncreasing(exclude: i))
                return true;

        return false;

        bool IsIncreasing(int exclude)
        {
            int? prev = null;

            for (var i = 0; i < nums.Length; i++)
            {
                if (i == exclude)
                    continue;

                if (prev >= nums[i])
                    return false;

                prev = nums[i];
            }

            return true;
        }
    }
}