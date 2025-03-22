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
        if (freq.Remove(1, out var count))
            result = count + count % 2 - 1;

        foreach (var num in freq.Keys)
        {
            var curr = num;
            var length = 1;

            while (freq[curr] >= 2 && freq.ContainsKey(curr * curr))
            {
                curr *= curr;
                length += 2;
            }

            result = Math.Max(result, length);
        }

        return result;
    }
}