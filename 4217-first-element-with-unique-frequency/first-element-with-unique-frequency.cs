using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int FirstUniqueFreq(int[] nums)
    {
        var numToFrq = new Dictionary<int, int>();
        var frqToCnt = new Dictionary<int, int>();

        foreach (var num in nums)
            GetValueRefOrAddDefault(numToFrq, num, out _) += 1;

        foreach (var val in numToFrq.Values)
            GetValueRefOrAddDefault(frqToCnt, val, out _) += 1;

        foreach (var num in nums)
        {
            var frq = numToFrq[num];
            if (frqToCnt[frq] == 1)
                return num;
        }

        return -1;
    }
}