public class Solution
{
    const int Limit = 10_000;
    static readonly BitArray isPrime = InitPrimes(Limit);

    public int MinOperations(int n, int m)
    {
        if (isPrime[n] || isPrime[m])
            return -1;

        var priorityQueue = new PriorityQueue<int, int>();
        var minCosts = new Dictionary<int, int>();
        var digitCount = (int)Math.Log10(n) + 1;
        priorityQueue.Enqueue(n, n);
        minCosts[n] = n;

        while (priorityQueue.TryDequeue(out var curr, out var currCost))
        {
            if (curr == m)
                return currCost;

            if (minCosts.GetValueOrDefault(curr, int.MaxValue) < currCost)
                continue;

            var placeValue = 1;

            for (var pos = 0; pos < digitCount; pos++)
            {
                var digit = curr / placeValue % 10;
                var wouldCreateLeadingZero = pos == digitCount - 1 && digit == 1;

                if (digit != 0 && !wouldCreateLeadingZero)
                    TryEnqueue(currCost, curr - placeValue);

                if (digit != 9)
                    TryEnqueue(currCost, curr + placeValue);

                placeValue *= 10;
            }
        }

        return -1;

        bool TryEnqueue(int costSoFar, int next)
        {
            if (isPrime[next])
                return false;

            var nextCost = costSoFar + next;

            if (minCosts.GetValueOrDefault(next, int.MaxValue) <= nextCost)
                return false;

            priorityQueue.Enqueue(next, nextCost);
            minCosts[next] = nextCost;
            return true;
        }
    }

    static BitArray InitPrimes(int limit)
    {
        var sieve = new BitArray(limit);
        sieve.SetAll(true);
        sieve[0] = false;
        sieve[1] = false;

        for (var i = 2; i * i < limit; i++)
        {
            if (!sieve[i])
                continue;

            for (var j = i * i; j < limit; j += i)
                sieve[j] = false;
        }

        return sieve;
    }
}