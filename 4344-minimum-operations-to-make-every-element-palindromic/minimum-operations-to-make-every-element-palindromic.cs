public class Solution
{
    static readonly List<int> odds = new List<int>();
    static readonly List<int> even = new List<int>();

    static Solution()
    {
        for (var i = 1; i <= 9; i++)
            Add(i);

        for (var i = 1; i <= 9_999; i++)
        {
            var digits = (int)Math.Log10(i) + 1;
            var reverse1 = i;

            for (var tmp = i; tmp > 0; tmp /= 10)
                reverse1 = reverse1 * 10 + tmp % 10;
            
            Add(reverse1);

            for (var j = 0; j <= 9; j++)
            {
                var reverse2 = i * 10 + j;

                for (var tmp = i; tmp > 0; tmp /= 10)
                    reverse2 = reverse2 * 10 + tmp % 10;
            
                Add(reverse2);
            }            
        }

        odds.Sort();
        even.Sort();

        void Add(int num)
        {
            if (int.IsEvenInteger(num))
                even.Add(num);
            else
                odds.Add(num);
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