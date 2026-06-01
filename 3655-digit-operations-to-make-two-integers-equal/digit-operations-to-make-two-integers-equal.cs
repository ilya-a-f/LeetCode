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

                if (digit != 0 && !(digit == 1 && i == digits - 1))
                {
                    var next = curr - scale * digit + scale * (digit - 1);
                    TryEnqueue(next, currCost + next);
                }

                if (digit != 9)
                {
                    var next = curr - scale * digit + scale * (digit + 1);
                    TryEnqueue(next, currCost + next);
                }
            }
        }

        return -1;

        bool TryEnqueue(int num, int cost)
        {
            if (isPrime[num] || costs[num] <= cost)
                return false;

            queue.Enqueue(num, cost);
            costs[num] = cost;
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