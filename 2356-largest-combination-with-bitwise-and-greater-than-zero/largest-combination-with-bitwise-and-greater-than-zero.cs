public class Solution
{
    public int LargestCombination(int[] candidates)
    {
        var result = 0;

        for (var i = 0; i < sizeof(int) * 8; i++)
        {
            var count = 0;

            foreach (var num in candidates)
            {
                count += num >> i & 1;
                result = Math.Max(result, count);
            }
        }

        return result;
    }
}