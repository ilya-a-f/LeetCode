public class Solution
{
    static readonly int[] odds;
    static readonly int[] even;

    static Solution()
    {
        var oddsList = new List<int>();
        var evenList = new List<int>();

        for (var i = 0; i <= 9_999; i++)
        {
            MakePalindrome(i, i);

            for (var j = 0; j <= 9; j++)
                MakePalindrome(i * 10 + j, i);
        }

        odds = oddsList.Order().ToArray();
        even = evenList.Order().ToArray();

        void MakePalindrome(int palindrome, int num)
        {
            for (; num > 0; num /= 10)
                palindrome = palindrome * 10 + num % 10;

            if (int.IsEvenInteger(palindrome))
                evenList.Add(palindrome);

            if (int.IsOddInteger(palindrome))
                oddsList.Add(palindrome);
        }
    }

    public long MinOperations(int[] nums) => nums.Sum(GetAnswer);

    public static long GetAnswer(int num)
    {
        var arr = num % 2 == 0 ? even : odds;
        var index = Array.BinarySearch(arr, num);
        var upperBound = Math.Abs(index + 1);

        var op1 = (num - arr[upperBound - 1]) / 2;
        if (upperBound == arr.Length)
            return op1;

        var op2 = (arr[upperBound] - num) / 2;
        return Math.Min(op1, op2);
    }
}