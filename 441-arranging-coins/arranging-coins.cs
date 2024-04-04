public class Solution
{
    public int ArrangeCoins(int n)
    {
        var min = 0;
        var max = n;

        while (min < max)
        {
            var rows = min + (max - min) / 2;
            var full = 1L * rows * (rows + 1) / 2;
            var rest = n - full;

            if (rest > rows)
            {
                min = rows + 1;
            }
            else
            {
                max = rows;
            }
        }

        return min;
    }
}