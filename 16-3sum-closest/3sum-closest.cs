public class Solution
{
    public int ThreeSumClosest(int[] nums, int target)
    {
        Array.Sort(nums);

        var res = int.MaxValue;

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == 0 || nums[i - 1] != nums[i])
                TwoSum(nums[i], nums.AsSpan(i + 1));
        }

        return res;

        void TwoSum(int num, ReadOnlySpan<int> span)
        {
            var left = 0;
            var right = span.Length - 1;

            while (left < right)
            {
                var sum = num + span[left] + span[right];

                if (res == int.MaxValue ||
                    sum * sum - 2 * sum * target <
                    res * res - 2 * res * target)
                    res = sum;

                if (sum == target)
                    return;

                if (sum < target)
                    left += 1;
                else
                    right -= 1;
            }
        }
    }
}