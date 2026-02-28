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

        for (var i = 1; i <= 100; i++)
        for (var j = i + 1; j <= 100; j++)
        {
            if (freq[i] != 0 && freq[j] != 0 &&
                freq[i] != freq[j])
                return [i, j];
        }

        return [-1, -1];
    }
}