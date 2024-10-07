public class Solution
{
    public int NumSub(string s)
    {
        var result = 0;
        var length = 0;

        foreach (var c in s)
        {
            length = (c == '1') ? length + 1 : 0;
            result += length;
            result %= 1_000_000_007;
        }

        return result;
    }
}