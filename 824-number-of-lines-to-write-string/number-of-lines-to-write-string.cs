public class Solution
{
    public int[] NumberOfLines(int[] widths, string s)
    {
        var lines = 0;
        var lastw = 0;

        foreach (var c in s)
        {
            var width = widths[c - 'a'];

            if (lastw + width > 100)
            {
                lines += 1;
                lastw = width;
            }
            else
            {
                lastw += width;
            }
        }

        return [lines + (lastw > 0 ? 1 : 0), lastw];
    }
}