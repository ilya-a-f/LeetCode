public class Solution
{
    public int[] ResultsArray(int[] nums, int k)
    {
        var lengths = new int[nums.Length];
        
        for (var i = 0; i < nums.Length; i++)
        {
            if (i > 0 && nums[i] == nums[i - 1] + 1)
                lengths[i] = lengths[i - 1] + 1;
            else
                lengths[i] = 1;
        }

        var result = new int[nums.Length - k + 1];

        for (int i = 0, j = k - 1; j < nums.Length; i++, j++)
        {
            if (lengths[j] >= k)            
                result[i] = nums[j];
            else
                result[i] = -1;
        }

        return result;
    }
}