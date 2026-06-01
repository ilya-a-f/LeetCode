public class Solution
{
    const int Max = 10_000;
    static readonly BitArray isPrime = InitPrimes(Max);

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

            var (digitPos, digitWeight) = (digitCount, 1);

            for (; digitPos --> 0; digitWeight *= 10)
            {
                var digitValue = curr / digitWeight % 10;
                var wouldCreateLeadingZero = digitPos == 0 && digitValue == 1;

                if (digitValue != 0 && !wouldCreateLeadingZero)
                    TryEnqueue(curr - digitWeight, currCost);

                if (digitValue != 9)
                    TryEnqueue(curr + digitWeight, currCost);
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

    static BitArray InitPrimes(int max)
    {
        var sieve = new BitArray(max);
        sieve.SetAll(true);
        sieve[0] = false;
        sieve[1] = false;

        for (var i = 2; i * i < max; i++)
        {
            if (!sieve[i])
                continue;

            for (var j = i * i; j < max; j += i)
                sieve[j] = false;
        }

        return sieve;
    }
}