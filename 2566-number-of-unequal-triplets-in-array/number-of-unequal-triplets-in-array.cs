public class Solution
{
    public int UnequalTriplets(int[] nums)
    {
        var result = 0;
        var freq = nums
            .GroupBy(num => num)
            .Select(g => g.Count())
            .ToArray();

        for (var i =     0; i < freq.Length - 2; i++)
        for (var j = i + 1; j < freq.Length - 1; j++)
        for (var k = j + 1; k < freq.Length - 0; k++)
        {
            result += freq[i] * freq[j] * freq[k];
        }

        return result;
    }
}