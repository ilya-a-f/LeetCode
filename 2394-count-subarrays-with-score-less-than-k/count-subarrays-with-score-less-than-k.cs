public class Solution
{
    public long CountSubarrays(int[] nums, long k)
    {
        var sum = 0L;
        var result = 0L;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            int Length() => right - left + 1;

            sum += nums[right];

            while (sum * Length() >= k)
                sum -= nums[left++];

            result += Length();
        }

        return result;
    }
}