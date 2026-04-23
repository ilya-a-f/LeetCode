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

            if (num % 10 != 0)
                TryEnqueue(1L * num * 10 + num % 10 - 1);

            if (num % 10 != 9)
                TryEnqueue(1L * num * 10 + num % 10 + 1);
        }

        return result;

        void TryEnqueue(long num)
        {
            if (num <= high)
                queue.Enqueue((int)num);
        }
    }
}