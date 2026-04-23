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
            if (num > high)
                continue;

            if (low <= num)
                result.Add(num);

            if (num > (int.MaxValue - num % 10 - 1) / 10)
                continue;

            if (num % 10 != 0)
                queue.Enqueue(num * 10 + num % 10 - 1);

            if (num % 10 != 9)
                queue.Enqueue(num * 10 + num % 10 + 1);
        }

        return result;
    }
}