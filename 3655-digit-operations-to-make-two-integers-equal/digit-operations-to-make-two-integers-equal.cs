public class Solution
{
    static readonly BitArray isPrime = InitPrimes();

    public int MinOperations(int n, int m)
    {
        if (isPrime[n] || isPrime[m])
            return -1;

        var queue = new PriorityQueue<int, int>();
        var costs = new Dictionary<int, int>();
        var digits = (int)Math.Log10(n) + 1;
        queue.Enqueue(n, n);
        costs[n] = n;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            if (curr == m)
                return currCost;

            if (costs.GetValueOrDefault(curr, int.MaxValue) < currCost)
                continue;

            for (int i = 0, scale = 1; i < digits; i++, scale *= 10)
            {
                var digit = curr / scale % 10;
                var allowLeadingZero = digit == 1 && i == digits - 1;

                if (digit != 0 && !allowLeadingZero)
                    TryEnqueue(curr - scale, currCost);

                if (digit != 9)
                    TryEnqueue(curr + scale, currCost);
            }
        }

        return -1;

        bool TryEnqueue(int next, int currCost)
        {
            if (isPrime[next])
                return false;

            var nextCost = next + currCost;

            if (costs.GetValueOrDefault(next, int.MaxValue) <= nextCost)
                return false;

            queue.Enqueue(next, nextCost);
            costs[next] = nextCost;
            return true;
        }
    }

    static BitArray InitPrimes()
    {
        const int Max = 10_000;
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