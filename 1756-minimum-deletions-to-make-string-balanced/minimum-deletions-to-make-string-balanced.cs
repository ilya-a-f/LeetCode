public class Solution
{
    public int MinimumDeletions(string s)
    {
        var a = s.Count('a');
        var b = 0;
        var result = a;

        foreach (var c in s)
        {
            a -= c == 'a' ? 1 : 0;
            b += c == 'b' ? 1 : 0;
            result = Math.Min(result, a + b);
        }

        return result;
    }
}