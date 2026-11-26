using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int FirstUniqueFreq(int[] nums)
    {
        var dict1 = new Dictionary<int, int>();
        var dict2 = new Dictionary<int, int>();

        foreach (var num in nums)
            GetValueRefOrAddDefault(dict1, num, out _) += 1;

        foreach (var val in dict1.Values)
            GetValueRefOrAddDefault(dict2, val, out _) += 1;

        foreach (var num in nums)
        {
            if (dict2[dict1[num]] == 1)
                return num;
        }

        return -1;
    }
}