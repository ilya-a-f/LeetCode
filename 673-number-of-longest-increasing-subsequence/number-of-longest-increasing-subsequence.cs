public class Solution
{
    public int FindNumberOfLIS(int[] nums)
    {
        var lens = Array.ConvertAll(nums, _ => 1);
        var counts = Array.ConvertAll(nums, _ => 1);
        CalculateLensAndCounts(nums, lens, counts);
        return CalculateResult(nums, lens, counts);
    }

    public void CalculateLensAndCounts(int[] nums, int[] lens, int[] counts)
    {
        var n = nums.Length;
        for (var i = 0; i < n; i++)
        for (var j = 0; j < i; j++)
        {
            if (nums[i] <= nums[j])
                continue;
            
            if (lens[i] < lens[j] + 1)
            {
                lens[i] = lens[j] + 1;
                counts[i] = 0;
            }

            if (lens[i] == lens[j] + 1)
            {
                counts[i] += counts[j];
            }
        }
    }

    public int CalculateResult(int[] nums, int[] lens, int[] counts)
    {
        var result = 0;
        var maxLen = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if (maxLen < lens[i])
            {
                maxLen = lens[i];
                result = 0;
            }

            if (maxLen == lens[i])
            {
                result += counts[i];
            }
        }

        return result;
    }
}