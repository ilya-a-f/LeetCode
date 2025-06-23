public class Solution
{
    const int MaxN = 100;

    public bool CheckPrimeFrequency(int[] nums) =>
        nums.GroupBy(n => n, (_, g) => g.Count()).Any(f => primes[f]);

    private static BitArray primes = new(MaxN + 1);

    static Solution()
    {
        primes[2] = true;

        for (var i = 3; i <= MaxN; i += 2)
        {
            var isPrime = true;

            for (var j = 3; isPrime && j * j <= i; j += 2)
                isPrime = i % j != 0;

            primes[i] = isPrime;
        }
    }
}