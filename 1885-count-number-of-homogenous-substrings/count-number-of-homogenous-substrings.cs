public class Solution
{
    public int CountHomogenous(string s)
    {
        var result = 0;
        var length = 0;
        char? p = null;

        foreach (var c in s)
        {
            length = (p == c) ? length + 1 : 1;
            result += length;
            result %= 1_000_000_007;
            p = c;
        }

        return result;
    }
}