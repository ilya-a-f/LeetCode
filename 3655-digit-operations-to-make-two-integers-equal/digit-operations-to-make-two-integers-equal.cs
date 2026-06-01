public class Solution
{
    const int Limit = 10_000;
    static readonly BitArray isPrime = InitPrimes(Limit);

    public int MinOperations(int n, int m)
    {
        if (isPrime[n] || isPrime[m])
            return -1;

        var priorityQueue = new PriorityQueue<int, int>();
        var bestCosts = new Dictionary<int, int>();
        var digitCount = (int)Math.Log10(n) + 1;
        priorityQueue.Enqueue(n, n);
        bestCosts[n] = n;

        while (priorityQueue.TryDequeue(out var currNum, out var currCost))
        {
            if (currNum == m)
                return currCost;

            if (bestCosts.GetValueOrDefault(currNum, int.MaxValue) < currCost)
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

        bool TryEnqueue(int currentCost, int nextNum)
        {
            if (isPrime[nextNum])
                return false;

            var nextCost = currentCost + nextNum;

            if (bestCosts.GetValueOrDefault(nextNum, int.MaxValue) <= nextCost)
                return false;

            priorityQueue.Enqueue(nextNum, nextCost);
            bestCosts[nextNum] = nextCost;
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