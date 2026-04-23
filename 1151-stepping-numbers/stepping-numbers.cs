public class Solution
{
    const int Limit = 2_000_000_000;

    public IList<int> CountSteppingNumbers(int low, int high)
    {
        var result = new List<int>();
        var queue = new Queue<int>();

        if (low == 0)
            result.Add(0);

        for (var i = 1; i <= 9; i++)
            queue.Enqueue(i);

        while (queue.TryDequeue(out var num))
        {
            if (low <= num && num <= high)
                result.Add(num);

            if (num >= high || num > Limit / 10)
                continue;

            if (num % 10 != 0)
                queue.Enqueue(num * 10 + num % 10 - 1);

            if (num % 10 != 9)
                queue.Enqueue(num * 10 + num % 10 + 1);
        }

        return result;
    }
}