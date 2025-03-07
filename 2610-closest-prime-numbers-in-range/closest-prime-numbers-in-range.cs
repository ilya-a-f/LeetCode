public class Solution
{
    public int[] ClosestPrimes(int left, int right)
    {
        int[] result = null;
        int prev = int.MinValue;
        int diff = int.MaxValue;

        foreach (var curr in GeneratePrimes(left, right))
        {
            if (prev != int.MinValue && curr - prev < diff)
            {
                result = [prev, curr];
                diff = curr - prev;

                if (diff == 2)
                    break;
            }

            prev = curr;
        }

        return result ?? [-1, -1];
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