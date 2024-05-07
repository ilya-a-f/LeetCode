public class Solution
{
    public int FindLHS(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            freq[num] = freq.GetValueOrDefault(num) + 1;

            if (freq.ContainsKey(num - 1))
                result = Math.Max(result, freq[num] + freq[num - 1]);

            if (freq.ContainsKey(num + 1))
                result = Math.Max(result, freq[num] + freq[num + 1]);
        }

        return result;
    }
}