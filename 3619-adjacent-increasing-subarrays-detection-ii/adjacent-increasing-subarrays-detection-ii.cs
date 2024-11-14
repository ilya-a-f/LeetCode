public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
        var len = new int[nums.Count];
        var k = 0;

        for (var i = 0; i < nums.Count; i++)
        {
            if (i > 0 && nums[i - 1] < nums[i])
                len[i] = len[i - 1] + 1;
            else
                len[i] = 1;
            
            var j = i - k - 1;
            
            if (j >= 0 && len[i] >= k + 1 && len[j] >= k + 1)
                k += 1;
        }

        return k;
    }
}