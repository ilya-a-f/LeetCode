public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        // "1" - special case
        if (freq.Remove(1, out var n))
            result = n + n % 2 - 1;

        foreach (var num in freq.Keys)
        {
            var curr = num;
            var length = 1;

            while (freq.GetValueOrDefault(curr) >= 2 &&
                1L * curr * curr <= int.MaxValue &&
                freq.ContainsKey(curr * curr))
            {
                curr *= curr;
                length += 2;
            }

            result = Math.Max(result, length);
        }

        return result;
    }
}