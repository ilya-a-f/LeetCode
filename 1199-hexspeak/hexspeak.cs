public class Solution
{
    public string ToHexspeak(string num)
    {
        Span<char> buffer = stackalloc char[num.Length];
        long.Parse(num).TryFormat(buffer, out var n, "X");

        for (var i = 0; i < n; i++)
        {
            switch (buffer[i])
            {
                case '0':
                    buffer[i] = 'O';
                    break;

                case '1':
                    buffer[i] = 'I';
                    break;

                case var c when c <= '9':
                    return "ERROR";
            }
        }

        return new string(buffer[..n]);
    }
}