public class Solution
{
    public int MaxSubarray(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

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
                if ((num - a) * 2 == num && freq.GetValueOrDefault(num - a) >= 2)
                    return false;

                if (GetCount(a, num - a) > 0)
                    return false;

                if (GetCount(a, a + num) > 0)
                    return false;
            }

            return true;

            int GetCount(int a, int b)
            {
                var c = freq.GetValueOrDefault(b);
                return (a == b) ? c - 1 : c;
            }
        }
    }
}