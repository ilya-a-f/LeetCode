public class Solution
{
    const int Max = 10_000;

    static BitArray isPrime = InitPrimes();

    public int MinOperations(int n, int m)
    {
        if (isPrime[n] || isPrime[m])
            return -1;

        var digits = (int)Math.Log10(n) + 1;
        Span<char> buffer = stackalloc char[digits];
        var queue = new PriorityQueue<int, int>();
        var costs = new Dictionary<int, int>();
        TryEnqueue(n, n);

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            if (curr == m)
                return currCost;

            if (costs.GetValueOrDefault(curr, int.MaxValue) < currCost)
                continue;

            curr.TryFormat(buffer, out var count);

            for (var i = 0; i < count; i++)
            {
                var digit = buffer[i];

                if (digit != '9')
                {
                    buffer[i] = (char)(buffer[i] + 1);
                    var next = int.Parse(buffer[..count]);
                    TryEnqueue(next, currCost + next);
                    buffer[i] = digit;
                }

                if (digit != '0')
                {
                    buffer[i] = (char)(buffer[i] - 1);
                    var next = int.Parse(buffer[..count]);
                    TryEnqueue(next, currCost + next);
                    buffer[i] = digit;
                }
            }
        }

        return -1;

        void TryEnqueue(int num, int cost)
        {
            if (isPrime[num])
                return;

            if (costs.GetValueOrDefault(num, int.MaxValue) > cost)
            {
                queue.Enqueue(num, cost);
                costs[num] = cost;
            }
        }
    }

    static BitArray InitPrimes()
    {
        var arr = new BitArray(Max);
        arr.SetAll(true);
        arr[0] = false;
        arr[1] = false;

        for (var i = 2; i * i < Max; i++)
        {
            if (!arr[i])
                continue;

            for (var j = i * i; j < Max; j += i)
                arr[j] = false;
        }

        return arr;
    }
}