public class Solution
{
    static readonly int Limit = (int)Math.Sqrt(int.MaxValue);

    public int MaximumLength(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        // 1 = special case
        if (freq.TryGetValue(1, out var count))
        {
            result = count + count % 2 - 1;
            freq.Remove(1);
        }

        foreach (var num in freq.Keys)
        {
            var sqrt = (int)Math.Sqrt(num);
            if (sqrt * sqrt == num && freq.GetValueOrDefault(sqrt) >= 2)
                continue;

            var curr = num;
            var length = 1;

            while (curr <= Limit && freq[curr] >= 2 && freq.ContainsKey(curr * curr))
            {
                curr *= curr;
                length += 2;
            }

            result = Math.Max(result, length);
        }

        return result;
    }
}