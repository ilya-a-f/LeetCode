public class Solution
{
    public string ToHexspeak(string num)
    {
        var hex = long.Parse(num).ToString("X");
        var buf = hex.ToCharArray().AsSpan();

        if (buf.ContainsAnyInRange('2', '9'))
            return "ERROR";

        buf.Replace('0', 'O');
        buf.Replace('1', 'I');
        return new string(buf);
    }
}