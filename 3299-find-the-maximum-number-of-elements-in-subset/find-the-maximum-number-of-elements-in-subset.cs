public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        if (freq.TryGetValue(1, out var ones))
        {
            result = ones + ones % 2 - 1;
            freq.Remove(1);
        }        

        foreach (var num in freq.Keys)
        {
            if (!TryGetExactSqrt(num, out var sqrt) ||
                freq.GetValueOrDefault(sqrt) <= 1)
            {
                var length = 1;
                var current = num;

                while (freq[current] >= 2 &&
                    1L * current * current <= int.MaxValue &&
                    freq.ContainsKey(current * current))
                {
                    length += 2;
                    current *= current;
                }

                result = Math.Max(result, length);
            }
        }

        return result;

        bool TryGetExactSqrt(int num, out int sqrt)
        {

            sqrt = (int)Math.Sqrt(num);
            return sqrt * sqrt == num;
        }
    }
}