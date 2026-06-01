public class Solution
{
    const int Max = 10_000;

    static readonly BitArray isPrime = InitPrimes();

    public int MinOperations(int n, int m)
    {
        if (isPrime[n] || isPrime[m])
            return -1;

        var queue = new PriorityQueue<int, int>();
        var digits = (int)Math.Log10(n) + 1;
        var costs = new int[Max];

        Array.Fill(costs, int.MaxValue);
        queue.Enqueue(n, n);
        costs[n] = n;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            if (curr == m)
                return currCost;

            if (costs[curr] < currCost)
                continue;

            for (var i = 0; i < digits; i++)
            {
                var scale = (int)Math.Pow(10, i);
                var digit = curr / scale % 10;

                if (digit != 0)
                    TryEnqueue(curr - scale, currCost);

                if (digit != 9)
                    TryEnqueue(curr + scale, currCost);
            }
        }

        return -1;

        bool TryEnqueue(int next, int currCost)
        {
            var haveLeadingZero = (int)Math.Log10(next) + 1 != digits;
            var nextCost = next + currCost;

            if (haveLeadingZero || isPrime[next] || costs[next] <= nextCost)
                return false;

            queue.Enqueue(next, nextCost);
            costs[next] = nextCost;
            return true;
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