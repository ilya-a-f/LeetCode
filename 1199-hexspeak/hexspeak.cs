public class Solution
{
    public string ToHexspeak(string num)
    {
        Span<char> buffer = stackalloc char[12];
        long.Parse(num).TryFormat(buffer, out var n, "X");
        buffer.Replace('0', 'O');
        buffer.Replace('1', 'I');
        buffer = buffer[..n];

        if (buffer.ContainsAnyExcept("ABCDEFIO"))
            return "ERROR";

        return new string(buffer);
    }
}