public class Solution
{
    public int[] ClosestPrimes(int left, int right)
    {
        int? num1 = null;
        int? num2 = null;
        int? prev = null;

        foreach (var i in GeneratePrimes(left, right))
        {
            if (i >= left)
            {
                if ((i - prev != null && i - prev < num2 - num1) || num2 - num1 == null)
                    (num1, num2) = (prev, i);

                prev = i;
            }

            if (num2 - num1 == 2)
                break;
        }

        return num1.HasValue && num2.HasValue ? [num1.Value, num2.Value] : [-1, -1];
    }

    public IEnumerable<int> GeneratePrimes(int left, int right)
    {
        var isPrime = new BitArray(right + 1, true);
        isPrime[0] = false;
        isPrime[1] = false;
        var i = 2;

        for (; i * i <= right; i++)
        {
            if (isPrime[i])
            {
                if (i >= left)
                    yield return i;

                for (var j = i * i; j <= right; j += i)
                    isPrime[j] = false;
            }
        }

        for (; i <= right; i++)
            if (i >= left && isPrime[i])
                yield return i;
    }
}