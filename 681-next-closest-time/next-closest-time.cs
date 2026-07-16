public class Solution
{
    public string NextClosestTime(string time)
    {
        Span<int> buffer = stackalloc int[4];
        Span<bool> digits = stackalloc bool[10];
        ParseTime(time, buffer, digits);

        for (var valid = false; !valid;)
        {
            for (var i = buffer.Length - 1; i >= 0; i--)
            {
                if (FindNextDigit(ref buffer[i], digits))
                    break;
            }

            var hh = buffer[0] * 10 + buffer[1];
            var mm = buffer[2] * 10 + buffer[3];
            valid = hh < 24 && mm < 60;
        }

        return string.Format("{0}{1}:{2}{3}",
            buffer[0], buffer[1], buffer[2], buffer[3]);
    }

    void ParseTime(string time, Span<int> buffer, Span<bool> digits)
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

    bool FindNextDigit(ref int digit, Span<bool> digits)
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