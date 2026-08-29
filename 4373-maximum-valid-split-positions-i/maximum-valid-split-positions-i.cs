public class Solution
{
    public int MaxValidSplits(int[] nums)
    {
        var span = nums.AsSpan();
        var result = CountSplits(nums);
        var buffer = new int[nums.Length - 1];

        for (var i = 0; i < nums.Length; i++)
        {
            span[..i].CopyTo(buffer);
            var dest = buffer.AsSpan(i..);
            span[(i + 1)..].CopyTo(dest);

            var count = CountSplits(buffer);
            result = Math.Max(result, count);
        }

        return result;

        static int CountSplits(int[] span)
        {
            //Console.WriteLine(string.Join(", ", span));
            //if (span.Length <= 1)
            //    return 0;

            var left2right = new int[span.Length];
            var right2left = new int[span.Length];

            {
                var gcd1 = span[0];            
                for (var i = 0; i < span.Length; i++)
                    gcd1 = left2right[i] = GCD(gcd1, span[i]);
            }

            {
                var gcd2 = span[^1];
                for (var i = 1; i <= span.Length; i++)
                    gcd2 = right2left[^i] = GCD(gcd2, span[^i]);
            }

            //Console.WriteLine($"l2r={string.Join(",", left2right)}");
            //Console.WriteLine($"r2l={string.Join(",", right2left)}");

            var count = 0;

            for (var i = 0; i < span.Length - 1; i++)
            {
                if (left2right[i] == right2left[i + 1])
                    count += 1;
            }

            //Console.WriteLine($"count={count}");
            return count;
        }

        static int GCD(int a, int b)
        {
            while (b != 0)
                (a, b) = (b, a % b);

            return a;
        }
    }
}