public class Solution
{
    public bool IsAdditiveNumber(string num)
    {
        var n = num.Length;
        for (var i = 1; i < n - 1; i++)
        {
            // Once first number has a leading zero (len>1), all larger i are equally invalid -> stop outer loop early
            if (i > 1 && num[0] == '0')
                break;

            for (var j = i + 1; j < n; j++)
            {
                // Once second number has a leading zero (len>1), all larger j are equally invalid -> stop inner loop early
                if (j - i > 1 && num[i] == '0')
                    break;

                var span1 = num.AsSpan(0, i);
                var span2 = num.AsSpan(i, j - i);

                var num1 = Int128.Parse(span1);
                var num2 = Int128.Parse(span2);
                var rest = num.AsSpan(j);

                while (!rest.IsEmpty)
                {
                    var num3 = num1 + num2;
                    var len3 = DigitLength(num3); // count digits without allocating a string

                    if (len3 > rest.Length)
                        break; // fail fast before touching the span/parsing

                    var candidate = rest[..len3];
                    // Compare numerically from the span directly, avoiding ToString() allocation
                    if (!Int128.TryParse(candidate, out var val3) || val3 != num3)
                        break;

                    (num1, num2) = (num2, num3);
                    rest = rest[len3..];
                }

                if (rest.IsEmpty)
                    return true;
            }
        }

        return false;
    }

    // Computes decimal digit count of a non-negative Int128 without allocating a string
    private static int DigitLength(Int128 value)
    {
        var len = 1;
        while (value >= 10)
        {
            value /= 10;
            len++;
        }
        return len;
    }
}