public class Solution
{
    const int MaxN = 100;

    public bool CheckPrimeFrequency(int[] nums) =>
        nums.GroupBy(n => n, (_, g) => g.Count()).Any(primes.Contains);

    private static HashSet<int> primes = new();

    static Solution()
    {
        primes.Add(2);

        for (var i = 3; i <= MaxN; i += 2)
        {
            var isPrime = true;

            for (var j = 3; isPrime && j * j <= i; j += 2)
                isPrime = i % j != 0;
            
            if (isPrime)
                primes.Add(i);
        }
    }
}