public class Solution
{
    public int[] ResultsArray(int[] nums, int k)
    {
        var len = 1;
        var prev = int.MinValue;
        var result = new int[nums.Length - k + 1];

        var lengths = Array.ConvertAll(nums, num =>
            len = prev == (prev = num) - 1 ? len + 1 : 1);

        for (int i = 0, j = k - 1; j < nums.Length; i++, j++)
            result[i] = lengths[j] >= k ? nums[j] : -1;

        return result;        
    }
}