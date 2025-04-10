public class Solution
{
    public int FindNumberOfLIS(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var lens = new int[n];
        var counts = new int[n];

        Array.Fill(lens, 1);
        Array.Fill(counts, 1);
        CalculateLensAndCounts();
        CalculateResult();
        return result;

        void CalculateLensAndCounts()
        {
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

        void CalculateResult()
        {
            var maxLen = 0;

            for (var i = 0; i < n; i++)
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
        }
    }
}