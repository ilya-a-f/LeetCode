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

        bool EatIncreasing(ref int index)
        {
            var ate = false;

            for (; index < nums.Length; index++)
            {
                if (nums[index] > nums[index - 1])
                    ate = true;
                else
                    break;
            }

            return ate;
        }

        bool EatDecreasing(ref int index)
        {
            var ate = false;

            for (; index < nums.Length; index++)
            {
                if (nums[index] < nums[index - 1])
                    ate = true;
                else
                    break;
            }

            return ate;
        }
    }
}