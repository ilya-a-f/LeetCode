public class Solution
{
    public bool CheckPrimeFrequency(int[] nums)
    {
        var freq = new int[MaxN + 1];
        foreach (var num in nums)
            freq[num] += 1;

        foreach (var f in freq)
            if (primes[f])
                return true;

        return false;
    }

    const int MaxN = 100;
    static bool[] primes = new bool[MaxN + 1];

    static Solution()
    {
        Array.Fill(primes, true);
        primes[0] = primes[1] = false;

        for (var i = 2; i <= MaxN; i++)
        for (var j = i * i; j <= MaxN; j += i)
            primes[j] = false;
    }
}