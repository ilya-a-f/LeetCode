public class Solution
{
    public int NumberOfAlternatingGroups(int[] colors)
    {
        var result = 0;
        var second = colors[^1];
        var third = colors[^2];

        foreach (var first in colors)
        {
            if (first == third &&
                first != second)
                result += 1;

            third = second;
            second = first;
        }

        return result;
    }
}