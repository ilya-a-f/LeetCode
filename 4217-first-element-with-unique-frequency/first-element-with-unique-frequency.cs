using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int FirstUniqueFreq(int[] nums)
    {
        var numToFrq = new Dictionary<int, int>();
        var frqToCnt = new Dictionary<int, int>();

        foreach (var num in nums)
            GetValueRefOrAddDefault(numToFrq, num, out _)++;

        foreach (var frq in numToFrq.Values)
            GetValueRefOrAddDefault(frqToCnt, frq, out _)++;

        foreach (var num in nums)
        {
            var frq  = numToFrq[num];
            var cnt  = frqToCnt[frq];
            if (cnt == 1) return num;
        }

        return -1;
    }
}