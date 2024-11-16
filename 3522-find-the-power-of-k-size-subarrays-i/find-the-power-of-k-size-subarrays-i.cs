public class Solution
{
    public int[] ResultsArray(int[] nums, int k)
    {
        var len = 0;
        var prev = int.MinValue;
        var result = new int[nums.Length - k + 1];
        var lengths = new int[nums.Length];

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] - nums[i - 1] == 1)            
                lengths[i] = lengths[i - 1] + 1;
            else
                lengths[i] = 0;

            prev = nums[i];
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