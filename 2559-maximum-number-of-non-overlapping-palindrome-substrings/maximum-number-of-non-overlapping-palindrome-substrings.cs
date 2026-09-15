public class Solution
{
    public int MaxPalindromes(string s, int k)
    {
        var oddLength = int.IsOddInteger(k) ? k : k + 1;
        var evenLength = int.IsEvenInteger(k) ? k : k + 1;

        var n = s.Length;
        var span = s.AsSpan();
        var dp = new int[n + 1];

        for (var i = 0; i < n; i++)
        {
            dp[i + 1] = Math.Max(dp[i + 1], dp[i]);
            //Console.WriteLine($"i={i} char={s[i]}");

            if (IsPalindrome(i, oddLength))
                dp[i + oddLength] = Math.Max(dp[i + oddLength], dp[i] + 1);
            
            if (IsPalindrome(i, evenLength))
                dp[i + evenLength] = Math.Max(dp[i + evenLength], dp[i] + 1);

            //Console.WriteLine($"i={i} dp={string.Join(',', dp)}");
        }

        return dp[n];

        bool IsPalindrome(int start, int length)
        {
            var end = start + length;

            if (start < 0 || start >= s.Length)
                return false;
            
            if (end < 0 || end > s.Length)
                return false;
            
            //Console.Write($"isPalindrome {s[start..end]}..");
            
            var span = s.AsSpan(start..end);
        
            for (var i = 0; i < span.Length / 2; i++)
            {
                var j = span.Length - i - 1;
                if (span[i] != span[j])
                {
                    //Console.WriteLine("no");
                    return false;
                }
            }

            //Console.WriteLine("yes");
            return true;
        }
    }
}