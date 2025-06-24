using System.Buffers;

public class Solution
{
    const int MaxN = 100;

    public bool CheckPrimeFrequency(int[] nums)
    {
        var freq = ArrayPool<int>.Shared.Rent(MaxN + 1);
        Array.Clear(freq);

        foreach (var num in nums)
            freq[num] += 1;

        foreach (var f in freq)
            if (prime[f])
            {
                ArrayPool<int>.Shared.Return(freq);
                return true;
            }

        ArrayPool<int>.Shared.Return(freq);
        return false;
    }

    static bool[] prime = CalcPrime(MaxN);

    static bool[] CalcPrime(int n)
    {
        var prime = new bool[n + 1];
        Array.Fill(prime, true);
        prime[0] = false;
        prime[1] = false;

        for (var i = 2; i * i <= n; i += 1)
        {
            if (prime[i])
            {
                for (var j = i * i; j <= n; j += i)
                    prime[j] = false;
            }
        }

        return prime;
    }
}