public class Solution
{
    public string ToHexspeak(string num)
    {
        Span<char> buffer = stackalloc char[num.Length];
        long.Parse(num).TryFormat(buffer, out var n, "X");
        buffer = buffer[..n];

        buffer.Replace('0', 'O');
        buffer.Replace('1', 'I');

        if (buffer.ContainsAnyInRange('2', '9'))
            return "ERROR";

        return new string(buffer);
    }
}