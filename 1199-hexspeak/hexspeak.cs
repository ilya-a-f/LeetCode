public class Solution
{
    public string ToHexspeak(string num)
    {
        var n = long.Parse(num);
        var s = Convert.ToString(n, 16).ToUpper();
        s = s.Replace('0', 'O').Replace('1', 'I');

        if (s.AsSpan().ContainsAnyExcept("ABCDEFIO"))
            return "ERROR";

        return s;
    }
}