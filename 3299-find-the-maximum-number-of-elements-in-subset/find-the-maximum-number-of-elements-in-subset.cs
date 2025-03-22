public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        // 1 = special case
        if (freq.Remove(1, out var n))
            result = n + n % 2 - 1;

        foreach (var num in freq.Keys)
        {
            var sqrt = (int)Math.Sqrt(num);
            if (sqrt * sqrt == num && freq.GetValueOrDefault(sqrt) >= 2)
                continue;

            var curr = num;
            var length = 1;

            while (1L * curr * curr <= int.MaxValue &&
                freq.ContainsKey(curr * curr) &&
                freq[curr] >= 2)
            {
                curr *= curr;
                length += 2;
            }

            result = Math.Max(result, length);
        }

        return result;
    }
}