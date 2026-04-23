public class Solution
{
    public IList<int> CountSteppingNumbers(int low, int high)
    {
        var result = new List<int>();
        var queue = new Queue<int>();

        if (low == 0)
            result.Add(0);

        for (var i = 1; i <= 9 && i <= high; i++)
            queue.Enqueue(i);

        while (queue.TryDequeue(out var num))
        {
            if (low <= num)
                result.Add(num);

            var lastDigit = num % 10;
            var prev = num * 10L + lastDigit - 1;
            var next = num * 10L + lastDigit + 1;

            if (lastDigit != 0 && prev <= high)
                queue.Enqueue((int)prev);

            if (lastDigit != 9 && next <= high)
                queue.Enqueue((int)next);
        }

        return result;
    }
}