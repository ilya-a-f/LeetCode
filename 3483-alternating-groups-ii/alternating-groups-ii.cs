public class Solution
{
    public int NumberOfAlternatingGroups(int[] colors, int k)
    {
        var result = 0;
        var length = 0;
        int? prev = null;

        foreach (var color in colors.Concat(colors.Take(k - 1)))
        {
            length = prev != color ? length + 1 : 1;
            result += length >= k ? 1 : 0;
            prev = color;
        }

        return result;
    }
}