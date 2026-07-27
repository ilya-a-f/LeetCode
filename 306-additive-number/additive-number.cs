public class Solution
{
    public bool IsAdditiveNumber(string num)
    {
        for (var i = 1; i < num.Length - 1; i++)
        for (var j = i + 1; j < num.Length; j++)
        {
            var span = num.AsSpan();
            var span1 = span[0..i];
            var span2 = span[i..j];

            if (span1.Length > 1 && span1[0] == '0' ||
                span2.Length > 1 && span2[0] == '0')
                continue;

            var num1 = BigInteger.Parse(span1);
            var num2 = BigInteger.Parse(span2);
            span = span[j..];

            while (!span.IsEmpty)
            {
                var num3 = num1 + num2;
                var str3 = num3.ToString();
                if (!span.StartsWith(str3))
                    break;

                (num1, num2) = (num2, num3);
                span = span[str3.Length..];
            }

            if (span.IsEmpty)
                return true;
        }

        return false;
    }
}