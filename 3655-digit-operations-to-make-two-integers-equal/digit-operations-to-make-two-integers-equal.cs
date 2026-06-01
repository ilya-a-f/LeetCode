public class Solution
{
    const int SieveLimit = 10_000;

    static BitArray isPrime = new BitArray(SieveLimit);

    // Pre-allocate a fixed-size cost array to avoid per-call heap allocation and GC pressure
    static int[] minCostTo = new int[SieveLimit];

    static Solution() => BuildPrimeSieve(SieveLimit);

    public int MinOperations(int n, int m)
    {
        if (isPrime[n] || isPrime[m])
            return -1;

        var minHeap = new PriorityQueue<int, int>();

        // O(SieveLimit) fill is SIMD-optimized by the runtime and avoids per-key hashing
        Array.Fill(minCostTo, int.MaxValue);

        var digitCount = (int)Math.Log10(n) + 1;
        minHeap.Enqueue(n, n);
        minCostTo[n] = n;

        while (minHeap.TryDequeue(out var currNum, out var currCost))
        {
            if (currNum == m)
                return currCost;

            // Direct O(1) array index replaces dictionary GetValueOrDefault (no hashing)
            if (minCostTo[currNum] < currCost)
                continue;

            var placeValue = 1;

            for (var digitPos = 0; digitPos < digitCount; digitPos++)
            {
                var digit = currNum / placeValue % 10;
                var wouldCreateLeadingZero = digit == 1
                    && digitPos == digitCount - 1;

                if (digit != 0 && !wouldCreateLeadingZero)
                    TryEnqueue(currNum - placeValue, currCost);

                if (digit != 9)
                    TryEnqueue(currNum + placeValue, currCost);

                placeValue *= 10;
            }
        }

        return -1;

        bool TryEnqueue(int nextNum, int currCost)
        {
            if (isPrime[nextNum])
                return false;

            var nextCost = currCost + nextNum;

            // Direct array index: no hash lookup, no boxing, guaranteed cache-line locality
            if (minCostTo[nextNum] <= nextCost)
                return false;

            minHeap.Enqueue(nextNum, nextCost);
            minCostTo[nextNum] = nextCost;
            return true;
        }
    }

    static void BuildPrimeSieve(int limit)
    {
        isPrime.SetAll(true);
        isPrime[0] = false;
        isPrime[1] = false;

        for (var prime = 2; prime * prime < limit; prime++)
        {
            if (!isPrime[prime])
                continue;

            var composite = prime * prime;
            for (; composite < limit; composite += prime)
                isPrime[composite] = false;
        }
    }
}