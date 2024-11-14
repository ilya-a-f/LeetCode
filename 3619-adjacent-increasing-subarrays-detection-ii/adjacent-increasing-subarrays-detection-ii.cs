public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
        var k = 0;
        var len = new int[nums.Count];
        len[0] = 1;

        for (var i = 1; i < nums.Count; i++)
        {
            len[i] = nums[i - 1] < nums[i] ? len[i - 1] + 1 : 1;

            if (len[i] >= k + 1 && len.ElementAtOrDefault(i - k - 1) >= k + 1)
                k += 1;
        }

        return k;
    }
}