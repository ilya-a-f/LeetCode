public class Solution
{
    public int[] ClosestPrimes(int left, int right)
    {
        var prev = int.MaxValue;
        var diff = int.MaxValue;
        int[] result = [-1, -1];

        foreach (var i in GeneratePrimes(left, right))
        {
            if (prev != int.MaxValue && i - prev < diff)
            {
                result = [prev, i];
                if ((diff = i - prev) == 2)
                    break;
            }

            prev = i;
        }

        return result;
    }

    public IList<int> GeneratePrimes(int min, int max)
    {
        var isPrime = new BitArray(max + 1, true);
        var res = new List<int>();
        var i = 2;

        for (; i * i <= max; i++)
        {
            if (!isPrime[i])
                continue;

            if (i >= min)
                res.Add(i);

            for (var j = i * i; j <= max; j += i)
                isPrime[j] = false;
        }

        for (; i <= max; i++)
        {
            if (i >= min && isPrime[i])
                res.Add(i);
        }

        return res;
    }
}