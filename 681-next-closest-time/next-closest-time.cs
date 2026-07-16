public class Solution
{
    public string NextClosestTime(string time)
    {
        Span<bool> digits = stackalloc bool[10];
        Span<int> buffer = stackalloc int[4];
        ParseTime(time, digits, buffer);

        for (var valid = false; !valid;)
        {
            for (var i = 1; i <= buffer.Length; i++)
            {
                if (FindNextDigit(ref buffer[^i], digits))
                    break;
            }

            var hh = buffer[0] * 10 + buffer[1];
            var mm = buffer[2] * 10 + buffer[3];
            valid = hh < 24 && mm < 60;
        }

        var resHH = buffer[0] * 10 + buffer[1];
        var resMM = buffer[2] * 10 + buffer[3];
        var result = new TimeOnly(resHH, resMM);
        return result.ToString("HH:mm");
    }

    void ParseTime(string time, Span<bool> digits, Span<int> buffer)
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