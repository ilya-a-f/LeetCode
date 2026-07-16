public class Solution
{
    public string NextClosestTime(string time)
    {
        var buffer = new int[4];
        var digits = new bool[10];
        var places = new[] { 0, 1, 3, 4 };

        for (var i = 0; i < places.Length; i++)
        {
            var place = places[i];
            var digit = time[place] - '0';
            digits[digit] = true;
            buffer[i] = digit;
        }

        var valid = false;

        while (!valid)
        {
            for (var i = buffer.Length - 1; i >= 0; i--)
            {
                if (TryNext(ref buffer[i], digits))
                    break;
            }

            var hh = buffer[0] * 10 + buffer[1];
            var mm = buffer[2] * 10 + buffer[3];
            valid = hh < 24 && mm < 60;
        }

        var hours = buffer[0] * 10 + buffer[1];
        var minutes = buffer[2] * 10 + buffer[3];
        return $"{hours:d2}:{minutes:d2}";
    }

    bool TryNext(ref int num, bool[] digits)
    {
        for (var i = num + 1; i <= 9; i++)
        {
            if (digits[i])
            {
                num = i;
                return true;
            }
        }

        for (var i = 0; i <= num; i++)
        {
            if (digits[i])
            {
                num = i;
                return false;
            }
        }

        throw new Exception("Unreachable code");
    }
}