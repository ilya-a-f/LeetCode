public class Solution
{
    public int CountTriples(int n)
    {
        var count = 0;

        for (var a = 1; a <= n; a++)
        for (var b = 1; b <= n; b++)
        {
            var c = Math.Sqrt(a * a + b * b);
            count += (1 <= c && c <= n && (int)c == c) ? 1 : 0;
        }

        return count;
    }
}