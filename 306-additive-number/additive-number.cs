public class Solution
{
    public bool IsAdditiveNumber(string num)
    {
        if (num.All(c => c == '0') && num.Length > 1)
            return true;

        for (var i = 0; i < num.Length; i++)
        for (var j = i; j < num.Length; j++)
        {
            var span1 = num.AsSpan(0..i);
            var span2 = num.AsSpan(i..j);

            if (span1.IsEmpty || span1.Length > 1 && span1[0] == '0' ||
                span2.IsEmpty || span2.Length > 1 && span2[0] == '0')
                continue;

            var num1 = BigInteger.Parse(span1);
            var num2 = BigInteger.Parse(span2);

            //Console.WriteLine($"Search 1={num1} 2={num2}");
            
            if (Search(num1, num2, j, level: 0))
                return true;
        }

        return false;

        bool Search(BigInteger num1, BigInteger num2, int curr, int level)
        {
            var pad = new string('\t', level);
            //Console.WriteLine($"{pad}{num1},{num2}");
              //          Console.WriteLine($"Search 1={num1} 2={num2}");

            if (curr == num.Length)
                return true;

            if (num[curr] == '0')
                return false;

            for (var next = curr + 1; next <= num.Length; next++)
            {
                var span = num[curr..next];
                var num3 = BigInteger.Parse(span);
                if (num1 + num2 == num3)
                    return Search(num2, num3, next, level + 1);
            }

            return false;
        }
    }
}