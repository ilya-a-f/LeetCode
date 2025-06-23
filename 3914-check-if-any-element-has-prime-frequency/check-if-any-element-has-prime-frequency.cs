public class Solution
{
    public bool CheckPrimeFrequency(int[] nums)
    {
        Span<int> test = stackalloc int[1];
        for (var i = 1; i <= 10; i++)
            test = stackalloc int[i];

        var freq = new int[MaxN + 1];
        foreach (var num in nums)
            freq[num] += 1;

        foreach (var f in freq)
            if (prime[f])
                return true;

        return false;
    }

    const int MaxN = 100;
    static bool[] prime = CalcPrime(MaxN);

    static bool[] CalcPrime(int n)
    {
        var prime = new bool[n + 1];
        Array.Fill(prime, true);
        prime[0] = prime[1] = false;

        for (var i = 2; i * i <= n; i += 1)
        {
            if (!prime[i])
                continue;

            for (var j = i * i; j <= n; j += i)
                prime[j] = false;
        }

        return prime;
    }
}