public class Solution
{
    public IList<IList<int>> ThreeSum(int[] nums)
    {
        Array.Sort(nums);

        var result = new List<IList<int>>();

        for (var i = 0; i < nums.Length && nums[i] <= 0; i++)
        {
            if (i == 0 || nums[i - 1] != nums[i])
                TwoSum(nums[i], nums.AsSpan(i + 1));
        }

        return result;

        void TwoSum(int target, ReadOnlySpan<int> span)
        {
            var left = 0;
            var right = span.Length - 1;

            while (left < right)
            {
                if (target + span[left] + span[right] > 0)
                {
                    right -= 1;
                    continue;
                }

                if (target + span[left] + span[right] < 0)
                {
                    left += 1;
                    continue;
                }

                result.Add([target, span[left++], span[right--]]);

                while (left < right && span[right] == span[right + 1])
                    right -= 1;

                while (left < right && span[left] == span[left - 1])
                    left += 1;
            }
        }
    }
}