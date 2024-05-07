public class Solution
{
    public int FindLHS(int[] nums)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            var numCount = freq[num] = freq.GetValueOrDefault(num) + 1;
            var minCount = freq.GetValueOrDefault(num - 1, int.MinValue);
            var maxCount = freq.GetValueOrDefault(num + 1, int.MinValue);
            result = Math.Max(result, numCount + minCount);
            result = Math.Max(result, numCount + maxCount);
        }

        return result;
    }
}