public class Solution
{
    public bool IsAdditiveNumber(string num)
    {
        var length = num.Length;
        Span<char> buffer = stackalloc char[length];

        for (var i = 1; i < num.Length - 1; i++)
        for (var j = i + 1; j < num.Length; j++)
        {
            var span1 = num.AsSpan(0..i);
            var span2 = num.AsSpan(i..j);

            if (span1.Length > 1 && span1[0] == '0' ||
                span2.Length > 1 && span2[0] == '0')
                continue;

            var num1 = Int128.Parse(span1);
            var num2 = Int128.Parse(span2);
            var rest = num.AsSpan(j..);

            while (!rest.IsEmpty)
            {
                var num3 = num1 + num2;
                num3.TryFormat(buffer, out var digits);

                if (!rest.StartsWith(buffer[..digits]))
                    break;

                (num1, num2) = (num2, num3);
                rest = rest[digits..];
            }

            if (rest.IsEmpty)
                return true;
        }

        return false;
    }
}