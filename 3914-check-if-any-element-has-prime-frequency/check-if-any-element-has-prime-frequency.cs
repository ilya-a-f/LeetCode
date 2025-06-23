public class Solution
{
    const int MaxN = 100;

    public bool CheckPrimeFrequency(int[] nums)
    {
        Span<int> freq = stackalloc int[MaxN + 1];

        foreach (var num in nums)
            freq[num] += 1;

        foreach (var f in freq)
            if (prime[f])
                return true;

        return false;
    }

    static bool[] prime = CalcPrime(MaxN);

    static bool[] CalcPrime(int n)
    {
        var prime = new bool[n + 1];
        Array.Fill(prime, true);
        prime[0] = prime[1] = false;

        for (var i = 2;; i += 1)
        {
            if (!prime[i])
                continue;
            
            var j = i * i;
            if (j >= n)
                break;

            for (; j <= n; j += i)
                prime[j] = false;
        }

        return prime;
    }
}