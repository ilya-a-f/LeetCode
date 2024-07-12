public class Solution
{
    public int NumberOfAlternatingGroups(int[] colors)
    {
        var result = 0;
        var length = colors.Length;
        colors = [..colors, ..colors];

        for (var i = 0; i < length; i++)
        {
            if (colors[i] != colors[i + 1] &&
                colors[i + 1] != colors[i + 2])
                result += 1;
        }

        return result;
    }
}