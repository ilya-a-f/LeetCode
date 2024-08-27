public class Solution
{
    public int[] GetFinalState(int[] nums, int k, int multiplier)
    {
        for (var i = 0; i < k; i++)
        {
            ref var min = ref nums[0];

            foreach (ref var num in nums.AsSpan())
                if (num < min)
                    min = ref num;

            min *= multiplier;
        }

        return nums;
    }
}