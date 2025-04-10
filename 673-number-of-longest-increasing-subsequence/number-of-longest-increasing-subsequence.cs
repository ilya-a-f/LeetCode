public class Solution
{
    public int FindNumberOfLIS(int[] nums)
    {
        var lengths = Array.ConvertAll(nums, _ => 1);
        var numbers = Array.ConvertAll(nums, _ => 1);
        CalculateDP(nums, lengths, numbers);
        return FindResult(lengths, numbers);
    }

    public void CalculateDP(int[] nums, int[] lengths, int[] numbers)
    {
        var n = nums.Length;
        for (var i = 0; i < n; i++)
        for (var j = 0; j < i; j++)
        {
            if (nums[i] <= nums[j])
                continue;
            
            if (lengths[i] < lengths[j] + 1)
            {
                lengths[i] = lengths[j] + 1;
                numbers[i] = 0;
            }

            if (lengths[i] == lengths[j] + 1)
            {
                numbers[i] += numbers[j];
            }
        }
    }

    public int FindResult(int[] lengths, int[] numbers)
    {
        var result = 0;
        var maxLen = 0;

        for (var i = 0; i < lengths.Length; i++)
        {
            if (maxLen < lengths[i])
            {
                maxLen = lengths[i];
                result = 0;
            }

            if (maxLen == lengths[i])
            {
                result += numbers[i];
            }
        }

        return result;
    }
}