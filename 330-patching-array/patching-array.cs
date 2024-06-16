public class Solution
{
    public int MinPatches(int[] nums, int n)
    {
        var index = 0;
        var result = 0;
        var canForm = 0;

        while (canForm >= 0 && canForm < n)
        {
            var needNext = canForm + 1;

            if (index < nums.Length && nums[index] <= needNext)
            {
                canForm += nums[index];
                index += 1;
            }
            else
            {
                canForm += needNext;
                result += 1;
            }
        }

        return result;
    }
}