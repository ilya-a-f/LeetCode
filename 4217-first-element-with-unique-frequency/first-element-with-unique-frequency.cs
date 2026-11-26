using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int FirstUniqueFreq(int[] nums)
    {
        var num2freq = new Dictionary<int, int>();
        var freq2cnt = new Dictionary<int, int>();

        foreach (var num in nums)
            GetValueRefOrAddDefault(num2freq, num, out _) += 1;

        foreach (var val in num2freq.Values)
            GetValueRefOrAddDefault(freq2cnt, val, out _) += 1;

        foreach (var num in nums)
        {
            var freq = num2freq[num];
            if (freq2cnt[freq] == 1)
                return num;
        }

        return -1;
    }
}