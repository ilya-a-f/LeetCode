public class Solution
{
    public int CountHomogenous(string s)
    {
        var result = 0;
        var length = 0;
        char? prev = null;

        foreach (var c in s)
        {
            length = c == prev ? length + 1 : 1;
            result += length;
            result %= 1_000_000_007;
            prev = c;
        }

        return result;
    }
}