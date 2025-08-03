public class Solution
{
    public bool IsTrionic(int[] nums)
    {
        var index = 1;
        return
            EatIncreasing(ref index) &&
            EatDecreasing(ref index) &&
            EatIncreasing(ref index) &&
            index == nums.Length;

        bool EatIncreasing(ref int start)
        {
            var len = 0;

            for (; start + len < nums.Length; len++)
            {
                if (nums[start + len] <= nums[start + len - 1])
                    break;
            }

            index += len;
            return len != 0;
        }

        bool EatDecreasing(ref int start)
        {
            var len = 0;

            for (; start + len < nums.Length; len++)
            {
                if (nums[start + len] >= nums[start + len - 1])
                    break;
            }

            index += len;
            return len != 0;
        }
    }
}