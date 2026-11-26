using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int FirstUniqueFreq(int[] nums)
    {
        var freqs = new Dictionary<int, int>();
        var count = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            ref var f = ref GetValueRefOrAddDefault(freqs, num, out _);
            GetValueRefOrAddDefault(count, f, out _) -= 1;
            GetValueRefOrAddDefault(count, ++f, out _)++;
        }

        foreach (var num in nums)
        {
            if (count[freqs[num]] == 1)
                return num;
        }

        return -1;
    }
}