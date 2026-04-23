public class Solution
{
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

            if (num >= high || num >= int.MaxValue / 10)
                continue;

            var digit = num % 10;

            if (digit != 0)
                queue.Enqueue(num * 10 + digit - 1);

            if (digit != 9)
                queue.Enqueue(num * 10 + digit + 1);
        }

        return result;
    }
}