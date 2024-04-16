public class Solution
{
    public int CountTriples(int n)
    {
        var count = 0;

        for (var a = 1; a <= n; a++)
        for (var b = 1; b <= n; b++)
        {
            var c = Math.Sqrt(a * a + b * b);
            if (1 <= c && c <= n && c == (int)c)
            {
                count += 1;
            }
        }

        return count;
    }
}