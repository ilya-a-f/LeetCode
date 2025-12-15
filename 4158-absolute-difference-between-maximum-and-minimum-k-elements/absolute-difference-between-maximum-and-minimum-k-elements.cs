public class Solution
{
    public int AbsDifference(int[] nums, int k)
    {
        var max = nums.Max();
        var freq = new int[max + 1];
        foreach (var num in nums)
            freq[num] += 1;
        
        int minCount = k, minSum = 0;
        int maxCount = k, maxSum = 0;

        for (var i = 0; i < max + 1 && (minCount > 0 || maxCount > 0); i++)
        {
            var j = freq.Length - i - 1;
            {
                var count = Math.Min(minCount, freq[i]);
                minSum += count * i;
                minCount -= count;
            }
            
            {
                var count = Math.Min(maxCount, freq[j]);
                maxSum += count * j;
                maxCount -= count;
            }
        }

        return maxSum - minSum;
                                        
    }
}