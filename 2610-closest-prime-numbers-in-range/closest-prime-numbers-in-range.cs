public class Solution
{
    public int[] ClosestPrimes(int left, int right)
    {
        int? num1 = null;
        int? num2 = null;
        int? prev = null;
        int? diff = null;

        foreach (var i in GeneratePrimes(left, right))
        {
            if (prev != null && i - prev < diff || diff == null)
            {
                (num1, num2) = (prev, i);
                if ((diff = num2 - num1) == 2)
                    break;
            }

            prev = i;
        }

        return num1.HasValue && num2.HasValue ? [num1.Value, num2.Value] : [-1, -1];
    }

    public IEnumerable<int> GeneratePrimes(int min, int max)
    {
        var i = 2;
        var isPrime = new BitArray(max + 1);
        isPrime.SetAll(true);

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