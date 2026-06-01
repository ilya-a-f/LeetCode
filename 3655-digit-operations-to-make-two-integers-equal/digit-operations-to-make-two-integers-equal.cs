public class Solution
{
    const int Limit = 10_000;
    static readonly BitArray isPrime = InitPrimes(Limit);

    public int MinOperations(int n, int m)
    {
        if (isPrime[n] || isPrime[m])
            return -1;

        var digitCount = (int)Math.Log10(n) + 1;
        var queue = new PriorityQueue<int, int>();
        var minCosts = new Dictionary<int, int>();
        queue.Enqueue(n, n);
        minCosts[n] = n;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            if (curr == m)
                return currCost;

            if (minCosts.GetValueOrDefault(curr, int.MaxValue) < currCost)
                continue;

            var placeValue = 1;
            var remaining = (int)Math.Log10(n) + 1;

            for (; remaining --> 0; placeValue *= 10)
            {
                var digit = curr / placeValue % 10;
                var wouldCreateLeadingZero = remaining == 0 && digit == 1;

                if (digit != 0 && !wouldCreateLeadingZero)
                    TryEnqueue(curr - placeValue, currCost);

                if (digit != 9)
                    TryEnqueue(curr + placeValue, currCost);
            }
        }

        return -1;

        bool TryEnqueue(int next, int currCost)
        {
            if (isPrime[next])
                return false;

            var nextCost = currCost + next;

            if (minCosts.GetValueOrDefault(next, int.MaxValue) <= nextCost)
                return false;

            queue.Enqueue(next, nextCost);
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