public class Solution
{
    public bool IsAdditiveNumber(string num)
    {
        var span = num.AsSpan();

        for (var i = 1; i < span.Length - 1; i++)
        for (var j = i + 1; j < span.Length; j++)
        {
            var span1 = span[0..i];
            var span2 = span[i..j];

            if (span1.Length > 1 && span1[0] == '0' ||
                span2.Length > 1 && span2[0] == '0')
                continue;

            var num1 = BigInteger.Parse(span1);
            var num2 = BigInteger.Parse(span2);

            if (Search(num1, num2, span[j..]))
                return true;
        }

        return false;

        bool Search(BigInteger num1, BigInteger num2, ReadOnlySpan<char> span)
        {
            if (span.IsEmpty)
                return true;

            var num3 = num1 + num2;
            var str3 = num3.ToString();
            if (!span.StartsWith(str3))
                return false;

            return Search(num2, num3, span[str3.Length..]);
        }
    }
}