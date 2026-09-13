public class Solution {

    private static readonly int[] evenPalindromes;
    private static readonly int[] oddPalindromes;

    static Solution()
    {
        List<int> even = new List<int>();
        List<int> odd = new List<int>();

        // Generate all palindromes within int range.
        for (int prefix = 1; prefix <= 99999; prefix++)
        {
            // Odd length palindrome
            long p1 = MakePalindrome(prefix, true);

            if (p1 <= int.MaxValue)
            {
                if ((p1 & 1) == 0)
                    even.Add((int)p1);
                else
                    odd.Add((int)p1);
            }

            // Even length palindrome
            long p2 = MakePalindrome(prefix, false);

            if (p2 <= int.MaxValue)
            {
                if ((p2 & 1) == 0)
                    even.Add((int)p2);
                else
                    odd.Add((int)p2);
            }
        }

        even.Sort();
        odd.Sort();

        evenPalindromes = even.ToArray();
        oddPalindromes = odd.ToArray();
    }

    public long MinOperations(int[] nums)
    {
        long answer = 0;

        foreach (int num in nums)
        {
            int[] arr = (num & 1) == 0
                ? evenPalindromes
                : oddPalindromes;

            int pos = LowerBound(arr, num);

            long minDiff = long.MaxValue;

            if (pos < arr.Length)
            {
                minDiff = Math.Min(
                    minDiff,
                    (long)arr[pos] - num
                );
            }

            if (pos > 0)
            {
                minDiff = Math.Min(
                    minDiff,
                    (long)num - arr[pos - 1]
                );
            }

            answer += minDiff / 2;
        }

        return answer;
    }

    private static long MakePalindrome(int prefix, bool oddLength)
    {
        long result = prefix;

        int x = oddLength
            ? prefix / 10
            : prefix;

        while (x > 0)
        {
            result = result * 10 + (x % 10);
            x /= 10;
        }

        return result;
    }

    private int LowerBound(int[] arr, int target)
    {
        int left = 0;
        int right = arr.Length;

        while (left < right)
        {
            int mid = left + (right - left) / 2;

            if (arr[mid] < target)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}