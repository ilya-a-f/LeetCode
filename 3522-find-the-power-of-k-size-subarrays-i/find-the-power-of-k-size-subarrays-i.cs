public class Solution
{
    public int[] ResultsArray(int[] nums, int k)
    {
        var len = 1;
        var prev = int.MinValue;
        var result = new int[nums.Length - k + 1];
        var lengths = Array.ConvertAll(nums, num =>
            len = prev == (prev = num) - 1 ? len + 1 : 1);

        for (var i = 0; i <= nums.Length - k; i++)
        { 
            var j = i + k - 1;
            var good = lengths[j] >= k;
            result[i] = good ? nums[j] : -1;
        }

        return result;
    }
}