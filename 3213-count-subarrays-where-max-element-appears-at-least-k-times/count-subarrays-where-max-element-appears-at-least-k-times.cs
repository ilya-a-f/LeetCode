public class Solution
{
    public long CountSubarrays(int[] nums, int k)
    {
        var max = nums.Max();
        var result = 0L;
        var count = 0;

        for (int left = 0, right = 0; left < nums.Length; left++)
        {
            while (count < k && right < nums.Length)
                count += nums[right++] == max ? 1 : 0;
            
            if (count >= k)
                result += nums.Length - right + 1;

            count -= nums[left] == max ? 1 : 0;
        }

        return result;        
    }
}