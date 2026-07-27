public class Solution
{
    public bool IsAdditiveNumber(string num)
    {
        //if (num.AsSpan().Count('0') == num.Length && num.Length > 1)
        //    return true;

        for (var i = 1; i < num.Length - 1; i++)
        for (var j = i + 1; j < num.Length; j++)
        {
            var span1 = num.AsSpan(0..i);
            var span2 = num.AsSpan(i..j);

            if (span1.Length > 1 && span1[0] == '0' ||
                span2.Length > 1 && span2[0] == '0')
                continue;

            var num1 = BigInteger.Parse(span1);
            var num2 = BigInteger.Parse(span2);

            if (Search(num1, num2, j))
                return true;
        }

        return false;

        bool Search(BigInteger num1, BigInteger num2, int curr)
        {
            if (curr == num.Length)
                return true;

            for (var next = curr + 1; next <= num.Length; next++)
            {
                var span = num[curr..next];
                if (span.Length > 1 && span[0] == '0')
                    continue;

                var num3 = BigInteger.Parse(span);
                if (num3 == num1 + num2)
                    return Search(num2, num3, next);
            }

            return false;
        }
    }
}