public class Solution
{
    public int MaxSubarray(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>(500);

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            var next = nums[right];

            for (; !IsExpandPossible(next); left++)
            {
                if (--freq[nums[left]] == 0)
                    freq.Remove(nums[left]);
            }

            freq[next] = freq.GetValueOrDefault(next) + 1;
            result = Math.Max(result, right - left + 1);
        }

        return result;

        bool IsExpandPossible(int num)
        {
            foreach (var (a, f) in freq)
            {
                var ff = freq.GetValueOrDefault(num - a);

                if (a + a == num && ff >= 2 ||
                    a + a != num && ff > 0)
                    return false;

                if (freq.GetValueOrDefault(a + num) > 0)
                    return false;
            }

            return true;
        }
    }
}