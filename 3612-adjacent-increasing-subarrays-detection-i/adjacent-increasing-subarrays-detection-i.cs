public class Solution
{
    public bool HasIncreasingSubarrays(IList<int> nums, int k)
    {
        var lengths = new int[nums.Count];
        var length = 0;
        var prev = int.MinValue;

        for (var i = 0; i < nums.Count; i++)
        {
            lengths[i] = nums[i] > prev ? ++length : length = 1;            
            prev = nums[i];

            if (lengths[i] >= k && i - k >= 0 && lengths[i - k] >= k)
                return true;
        }

        return false;
    }
}