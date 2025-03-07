public class Solution
{
    public int[] ClosestPrimes(int left, int right)
    {
        int[] result = null;
        var prev = int.MinValue;
        var diff = int.MaxValue;
        return GeneratePrimes(left, right).Skip(1)
            .Zip(GeneratePrimes(left, right), (a,b) => new int[] { b, a })
            .DefaultIfEmpty([-1, -1])
            .MinBy(a => a[1] - a[0]);
/*
        foreach (var i in GeneratePrimes(left, right))
        {
            if (prev != int.MinValue && i - prev < diff)
            {
                result = [prev, i];
                diff = i - prev;
            }

            prev = i;
        }

        return result ?? [-1, -1];
        */
    }

    public IEnumerable<int> GeneratePrimes(int min, int max)
    {
        var isPrime = new BitArray(max + 1, true);
        var i = 2;

        for (; i * i <= max; i++)
        {
            if (!isPrime[i])
                continue;

            if (i >= min)
                yield return i;

            for (var j = i * i; j <= max; j += i)
                isPrime[j] = false;
        }

        for (; i <= max; i++)
        {
            if (i >= min && isPrime[i])
                yield return i;
        }
    }
}