public class Solution
{
    public int MinimumDeletions(string s)
    {
        var (a, b) = (0, 0);
        var result = a = s.Count('a');

        foreach (var c in s)
        {
            if (c == 'a')
                a--;
            else
                b++;

            result = Math.Min(result, a + b);
        }

        return result;
    }
}