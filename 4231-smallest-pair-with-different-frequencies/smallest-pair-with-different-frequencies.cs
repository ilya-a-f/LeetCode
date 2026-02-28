public class Solution
{
    public int[] MinDistinctFreqPair(int[] nums)
    {
        var min = int.MaxValue;
        var freq = new int[101];

        foreach (var num in nums)
        {
            min = Math.Min(min, num);
            freq[num] += 1;
        }

        for (var i = min + 1; i <= 100; i++)
        {
            if (freq[i] != 0 &&
                freq[i] != freq[min])
                return [min, i];
        }

        return [-1, -1];
    }
}