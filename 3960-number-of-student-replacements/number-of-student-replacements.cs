public class Solution
{
    public int TotalReplacements(int[] ranks)
    {
        var result = 0;
        var selected = ranks.ElementAtOrDefault(0);

        for (var i = 1; i < ranks.Length; i++)
        {
            if (selected > ranks[i])
            {
                selected = ranks[i];
                result += 1;
            }
        }

        return result;
    }
}