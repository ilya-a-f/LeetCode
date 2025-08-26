public class Solution
{
    public int TotalReplacements(int[] ranks)
    {
        var result = 0;
        var selected = int.MaxValue;

        foreach (var rank in ranks)
        {
            if (rank < selected)
            {
                selected = rank;
                result += 1;
            }
        }

        return result - 1;
    }
}