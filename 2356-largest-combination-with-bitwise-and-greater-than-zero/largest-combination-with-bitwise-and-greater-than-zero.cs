public class Solution
{
    public int LargestCombination(int[] candidates)
    {
        var dict = new Dictionary<int, int>();

        foreach (var num in candidates)
        {
            for (var i = 0; i < sizeof(int) * 8; i++)
            {
                dict.TryAdd(i, 0);
                dict[i] += num >> i & 1;
            }
        }

        return dict.Values.Max();
    }
}