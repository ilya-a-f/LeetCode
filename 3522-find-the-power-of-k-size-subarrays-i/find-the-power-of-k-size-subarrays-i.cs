public class Solution
{
    public int[] ResultsArray(int[] nums, int k)
    {
        var len = 0;
        var prev = int.MinValue;
        var result = new int[nums.Length - k + 1];
        var lengths = new int[nums.Length];

        for (var i = 0; i < nums.Length; i++)
        {
            lengths[i] = len = prev + 1 == (prev = nums[i]) ? len + 1 : 1;
        }
        

        for (var i = 0; i <= nums.Length - k; i++)
        { 
            var j = i + k - 1;

            if (lengths[j] - lengths[i] == k - 1)
                result[i] = nums[j];
            else
                result[i] = -1;
        }

        return result;
    }
}