public class Solution
{
    public int[] GetFinalState(int[] nums, int k, int multiplier)
    {
        while (k --> 0)
        {
            ref var min = ref nums[0];

            foreach (ref var num in nums.AsSpan())
                if (min > num)
                    min = ref num;

            min *= multiplier;
        }

        return nums;
    }
}