public class Solution
{
    static readonly List<int> odds = new List<int>();
    static readonly List<int> even = new List<int>();

    static Solution()
    {
        for (var i = 0; i <= 9_999; i++)
        {
            MakePalindrome(i, i);

            for (var j = 0; j <= 9; j++)
                MakePalindrome(i * 10 + j, i);
        }

        odds.Sort();
        even.Sort();

        void MakePalindrome(int palindrome, int num)
        {
            for (; num > 0; num /= 10)
                palindrome = palindrome * 10 + num % 10;

            if (int.IsEvenInteger(palindrome))
                even.Add(palindrome);
            else
                odds.Add(palindrome);
        }
    }

    public long MinOperations(int[] nums)
    {
        var result = 0L;

        foreach (var num in nums)
        {
            var ans = GetAnswer(num, out var t1, out var t2);
            //Console.WriteLine($"num={num} t1={t1} t2={t2} ans={ans}");
            result += ans;
        }

        return result;
    }
    
    long GetAnswer(int num, out int t1, out int t2)
    {
        var list = int.IsEvenInteger(num) ? even : odds;
        var index = list.BinarySearch(num);
        var upperBound = Math.Abs(index + 1);
        var (op1, op2) = (int.MaxValue, int.MaxValue);
        (t1, t2) = (int.MaxValue, int.MaxValue);

        if (upperBound < list.Count)
        {
            t2 = list[upperBound];
            op1 = (t2 - num) / 2;
        }
            
        if (upperBound > 0)
        {
            t1 = list[upperBound - 1];
            op2 = (num - t1) / 2;
        }

        return Math.Min(op1, op2);
    }
}