public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
        var k = 0;
        var lengths = new int[nums.Count];
        var length = 0;
        var prev = int.MinValue;

        for (var i = 0; i < nums.Count; i++)
        {
            lengths[i] = nums[i] > prev ? ++length : length = 1;            
            prev = nums[i];

            if (lengths[i] >= k + 1 && i - k - 1 >= 0 && lengths[i - k - 1] >= k + 1)
                k += 1;
        }

        return k;
    }
}