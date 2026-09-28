public class Solution
{
    public int MaxSubarray(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            var num = nums[right];

            for (; !IsExpandPossible(num); left++)
            {
                if (--freq[nums[left]] == 0)
                    freq.Remove(nums[left]);
            }

            freq[num] = freq.GetValueOrDefault(num) + 1;
            result = Math.Max(result, right - left + 1);
        }

        return result;

        bool IsExpandPossible(int num)
        {
            foreach (var a in freq.Keys)
            {
                if (freq.GetValueOrDefault(a + num) > 0)
                    return false;

                var f = freq.GetValueOrDefault(num - a);

                if (f > (a + a == num ? 1 : 0))
                    return false;
            }

            return true;
        }
    }
}