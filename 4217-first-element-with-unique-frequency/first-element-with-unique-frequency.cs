using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int FirstUniqueFreq(int[] nums)
    {
        var freqs = new Dictionary<int, int>();
        var count = new Dictionary<int, int>();

        foreach (var num in nums)
            freqs[num] = freqs.GetValueOrDefault(num) + 1;
        
        foreach (var val in freqs.Values)
            count[val] = count.GetValueOrDefault(val) + 1;

        foreach (var num in nums)
        {
            if (count[freqs[num]] == 1)
                return num;
        }

        return -1;
    }
}