public class Solution
{
    public string ToHexspeak(string num)
    {
        Span<char> buffer = stackalloc char[12];
        long.Parse(num).TryFormat(buffer, out var n, "X");
        buffer = buffer[..n];

        if (buffer.ContainsAnyInRange('2', '9'))
            return "ERROR";

        buffer.Replace('0', 'O');
        buffer.Replace('1', 'I');
        return new string(buffer);
    }
}