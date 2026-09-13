public class Solution
{
    static readonly int[] odds;
    static readonly int[] evens;

    public long MinOperations(int[] nums)
    {
        var result = 0L;

        foreach (var num in nums)
        {
            var arr = num % 2 == 0 ? evens : odds;
            var index = arr.BinarySearch(num);
            var upperBound = Math.Max(index, ~index);

            var diff1 = num - arr[upperBound - 1];
            var diff2 = arr[upperBound] - num;
            result += Math.Min(diff1, diff2) / 2;
        }

        return result;
    }

    static Solution()
    {
        var oddsList  = new List<int>() { 0, int.MaxValue };
        var evensList = new List<int>() { 0, int.MaxValue };

        for (var i = 0; i <= 9_999; i++)
        {
            int rank = 1, rev = 0;

            for (var tmp = i; tmp > 0; tmp /= 10)
            {
                rev = rev * 10 + tmp % 10;
                rank = rank * 10;
            }

            AddPalindrome(i * rank + rev);

            for (var j = 0; j <= 9; j++)
                AddPalindrome((i * 10 + j) * rank + rev);
        }

        odds = oddsList.Order().ToArray();
        evens = evensList.Order().ToArray();

        void AddPalindrome(int palindrome)
        {
            if (palindrome != 0 && int.IsOddInteger(palindrome))
                oddsList.Add(palindrome);

            if (palindrome != 0 && int.IsEvenInteger(palindrome))
                evensList.Add(palindrome);
        }
    }
}