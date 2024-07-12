public class Solution
{
    public int NumberOfAlternatingGroups(int[] colors)
    {
        var result = 0;

        for (var i = 0; i < colors.Length; i++)
        {
            var a = colors[i];
            var b = colors[(i + 1) % colors.Length];
            var c = colors[(i + 2) % colors.Length];
            result += (a * (1 - b) * c) + ((1 - a) * b * (1 - c));;
        }

        return result;
    }
}