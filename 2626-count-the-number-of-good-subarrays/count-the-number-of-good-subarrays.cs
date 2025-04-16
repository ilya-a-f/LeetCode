public class Solution
{
    public long CountGood(int[] nums, int k)
    {
        var result = 0L;        
        var dict = new Dictionary<int, int>();
        var pairs = 0;

        for (int left = 0, right = 0; left < nums.Length; left++)
        {
            while (pairs < k && right < nums.Length)
            {
                var num = nums[right];
                var curr = dict.GetValueOrDefault(num);
                pairs += curr;
                dict[num] = curr + 1;
                right += 1;
            }

            if (pairs >= k)
                result += nums.Length - right + 1;

            pairs -= --dict[nums[left]];
        }

        return result;
    }
}