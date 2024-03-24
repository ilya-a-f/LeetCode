public class Solution
{
    public int[] NumberOfLines(int[] widths, string s)
    {
        var lines = 1;
        var lastw = 0;

        var result = s
            .Select(c => widths[c - 'a'])
            .Aggregate(new int[] {1, 0}, (res, width) =>
            {
                if (res[1] + width > 100)
                {
                    res[0] += 1;
                    res[1] = width;
                }
                else
                {
                    res[1] += width;
                }

                return res;
            });

        return result;
    }
}