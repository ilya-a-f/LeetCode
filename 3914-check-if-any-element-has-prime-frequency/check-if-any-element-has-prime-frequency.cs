public class Solution
{
    const int MaxN = 100;

    public bool CheckPrimeFrequency(int[] nums) =>
        nums.GroupBy(n => n, (_, g) => g.Count()).Any(f => primes[f]);

    private static BitArray primes = new(MaxN + 1, true);

    static Solution()
    {
        primes[0] = primes[1] = false;

        for (var i = 2; i <= MaxN; i++)
        for (var j = i * i; j <= MaxN; j += i)
            primes[j] = false;
    }
}