public class Solution
{
    public string NextClosestTime(string time)
    {
        Span<bool> digits = stackalloc bool[10];
        Span<int> buffer = stackalloc int[4];
        ParseTime(time, digits, buffer);

        do
        {
            for (var i = buffer.Length - 1; i >= 0; i--)
            {
                if (FindNextDigit(ref buffer[i], digits))
                    break;
            }
        }
        while (!IsValidTime(buffer));

        return string.Format("{0}{1}:{2}{3}",
            buffer[0], buffer[1], buffer[2], buffer[3]);
    }

    static bool IsValidTime(Span<int> buffer) =>
        (buffer[0] < 2 || buffer[0] == 2 && buffer[1] < 4) && buffer[2] < 6;

    static void ParseTime(string time, Span<bool> digits, Span<int> buffer)
    {
        var places = new[] { 0, 1, 3, 4 };

        for (var i = 0; i < places.Length; i++)
        {
            var place = places[i];
            var digit = time[place] - '0';
            digits[digit] = true;
            buffer[i] = digit;
        }
    }

    static bool FindNextDigit(ref int digit, Span<bool> digits)
    {
        for (var next = digit + 1; next <= 9; next++)
        {
            if (digits[next])
            {
                digit = next;
                return true;
            }
        }

        for (var next = 0; next <= digit; next++)
        {
            if (digits[next])
            {
                digit = next;
                return false;
            }
        }

        throw new Exception("Unreachable code");
    }
}