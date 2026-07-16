public class Solution
{
    public string NextClosestTime(string time)
    {
        Span<bool> digits = stackalloc bool[10];
        Span<byte> buf = stackalloc byte[4];
        ParseTime(time, digits, buf);

        do
        {
            for (var i = buf.Length - 1; i >= 0; i--)
            {
                if (FindNextDigit(ref buf[i], digits))
                    break;
            }
        }
        while (!IsValidTime(buf));

        return string.Format("{0}{1}:{2}{3}",
            buf[0], buf[1], buf[2], buf[3]);
    }

    static bool IsValidTime(Span<byte> buf) =>
        (buf[0] < 2 || buf[0] == 2 && buf[1] < 4) && buf[2] < 6;

    static void ParseTime(string time, Span<bool> digits, Span<byte> buf)
    {
        var places = new[] { 0, 1, 3, 4 };

        for (var i = 0; i < places.Length; i++)
        {
            var place = places[i];
            var digit = time[place] - '0';
            digits[digit] = true;
            buf[i] = (byte)digit;
        }
    }

    static bool FindNextDigit(ref byte digit, Span<bool> digits)
    {
        for (byte next = (byte)(digit + 1); next <= 9; next++)
        {
            if (digits[next])
            {
                digit = next;
                return true;
            }
        }

        for (byte next = 0; next <= digit; next++)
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