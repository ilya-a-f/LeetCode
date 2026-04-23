public class Solution
{
    public IList<int> CountSteppingNumbers(int low, int high)
    {
        var result = new List<int>();
        var queue = new Queue<int>();

        if (low == 0)
            result.Add(0);

        for (var i = 1; i <= 9; i++)
            TryEnqueue(i);

        while (queue.TryDequeue(out var num))
        {
            if (low <= num)
                result.Add(num);
            
            var next = 1L * num * 10;
            var lastDigit = num % 10;

            if (lastDigit != 0)
                TryEnqueue(next + lastDigit - 1);

            if (lastDigit != 9)
                TryEnqueue(next + lastDigit + 1);
        }

        return result;

        void TryEnqueue(long num)
        {
            if (num <= high)
                queue.Enqueue((int)num);
        }
    }
}