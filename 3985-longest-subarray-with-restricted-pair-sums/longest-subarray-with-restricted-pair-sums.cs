public class Solution
{
    public int MaxSubarray(int[] nums)
    {
        var result = 0;
        var maxNum = nums.Max();
        Span<int> freq = stackalloc int[maxNum + 1];

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            for (; !IsExpandPossible(nums[right], freq); left++)
                freq[nums[left]] -= 1;

            result = Math.Max(result, right - left + 1);
            freq[nums[right]] += 1;
        }

        return result;

        bool IsExpandPossible(int num, Span<int> freq)
        {
            for (var i = 1; i < freq.Length; i++)
            {
                if (freq[i] <= 0)
                    continue;

                if (i + num > 0 && i + num < freq.Length && freq[i + num] > 0)
                    return false;

                //if (i - num > 0 && i - num < freq.Length && freq[i - num] > 0)
                //    return false;

                if (num - i > 0 && num - i < freq.Length)
                {
                    // FIX: when num-i equals i, we need two distinct occurrences of i (i.e., freq[i] >= 2)
                    // instead of just freq[num - i] > 0, otherwise a single occurrence is wrongly
                    // counted as forming i + i == num.
                    if (num - i == i)
                    {
                        if (freq[i] >= 2)
                            return false;
                    }
                    else if (freq[num - i] > 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}