public class Solution
{
    public int[] GetFinalState(int[] nums, int k, int multiplier)
    {
        var span = nums.AsSpan();

        while (k --> 0)
        {
            ref var min = ref span[0];

            foreach (ref var num in span)
                if (min > num)
                    min = ref num;

            min *= multiplier;
        }

        return nums;
    }
}