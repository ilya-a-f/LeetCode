public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        if (freq.TryGetValue(1, out var count))
        {
            result = count + count % 2 - 1;
            freq.Remove(1);
        }

        var limit = (int)Math.Sqrt(int.MaxValue);

        foreach (var num in freq.Keys)
        {
            var sqrt = (int)Math.Sqrt(num);

            if (sqrt * sqrt != num || freq.GetValueOrDefault(sqrt) <= 1)
            {
                var length = 1;
                var current = num;

                while (freq[current] >= 2 && current <= limit && freq.ContainsKey(checked(current * current)))
                {
                    current *= current;
                    length += 2;
                }

                result = Math.Max(result, length);
            }
        }

        return result;
    }
}