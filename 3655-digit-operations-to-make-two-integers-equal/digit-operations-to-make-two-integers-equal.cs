public class Solution
{
    const int SieveLimit = 10_000;
    static readonly BitArray isPrime = BuildPrimeSieve(SieveLimit);

    public int MinOperations(int n, int m)
    {
        if (isPrime[n] || isPrime[m])
            return -1;

        var priorityQueue = new PriorityQueue<int, int>();
        var minCostTo = new Dictionary<int, int>();
        var digitCount = (int)Math.Log10(n) + 1;
        priorityQueue.Enqueue(n, n);
        minCostTo[n] = n;

        while (priorityQueue.TryDequeue(out var currNum, out var currCost))
        {
            if (currNum == m)
                return currCost;

            if (minCostTo.GetValueOrDefault(currNum, int.MaxValue) < currCost)
                continue;

            var placeValue = 1;

            for (var digitPos = 0; digitPos < digitCount; digitPos++)
            {
                var digit = currNum / placeValue % 10;
                var wouldCreateLeadingZero = digit == 1
                    && digitPos == digitCount - 1;

                if (digit != 0 && !wouldCreateLeadingZero)
                    TryEnqueue(currCost, currNum - placeValue);

                if (digit != 9)
                    TryEnqueue(currCost, currNum + placeValue);

                placeValue *= 10;
            }
        }

        return -1;

        bool TryEnqueue(int currCost, int nextNum)
        {
            if (isPrime[nextNum])
                return false;

            var nextCost = currCost + nextNum;

            if (minCostTo.GetValueOrDefault(nextNum, int.MaxValue) <= nextCost)
                return false;

            priorityQueue.Enqueue(nextNum, nextCost);
            minCostTo[nextNum] = nextCost;
            return true;
        }
    }

    static BitArray BuildPrimeSieve(int limit)
    {
        var sieve = new BitArray(limit);
        sieve.SetAll(true);
        sieve[0] = false;
        sieve[1] = false;

        for (var prime = 2; prime * prime < limit; prime++)
        {
            if (!sieve[prime])
                continue;

            var composite = prime * prime;
            for (; composite < limit; composite += prime)
                sieve[composite] = false;
        }

        return sieve;
    }
}