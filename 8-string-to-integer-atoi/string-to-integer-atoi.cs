public class Solution
{
    enum State { Whitespace, Signedness, Conversion, Rounding, };

    public int MyAtoi(string s)
    {
        var sign = 1;
        var index = 0;
        var result = 0L;
        var state = State.Whitespace;

        while (index < s.Length)
        {
            var c = s[index];

            switch (state)
            {
                case State.Whitespace:
                    if (char.IsWhiteSpace(c))
                        index++;
                    else
                        state = State.Signedness;
                    break;

                case State.Signedness:
                    if ("-+".Contains(c))
                    {
                        sign = (c == '-') ? -1 : +1;
                        index += 1;
                    }

                    state = State.Conversion;
                    break;

                case State.Conversion:
                    if (!char.IsDigit(c))
                    {
                        state = State.Rounding;
                        break;
                    }
                    
                    result = result * 10 + s[index++] - '0';
                    if (result > int.MaxValue || result < int.MinValue)
                        state = State.Rounding;
                    break;

                case State.Rounding:
                    return (int)long.Clamp(result * sign, int.MinValue, int.MaxValue);
            }
        }

        return (int)long.Clamp(result * sign, int.MinValue, int.MaxValue);
    }
}