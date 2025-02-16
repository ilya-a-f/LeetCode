public class Solution
{
    public int LargestUniqueNumber(int[] nums)
    {
        var dict = new SortedDictionary<int, int>();

        foreach (var num in nums)
            dict[-num] = dict.GetValueOrDefault(-num) + 1;

        var result = -1;
        foreach (var kv in dict)
        {
            if (kv.Value == 1)
                return -kv.Key;
        }

        return result;
    }
}