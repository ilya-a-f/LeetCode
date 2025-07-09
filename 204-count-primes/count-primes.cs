public class Solution
{
    const int MaxN = 5 * 1_000_000;
    static List<int> primes = new();

    static Solution()
    {
        var prime = new BitArray((MaxN + 1) / 2);
        var sqrt = Math.Sqrt(MaxN);
        prime.SetAll(true);
        primes.Add(2);

        for (var i = 3; i <= MaxN; i += 2)
        {
            if (prime[i / 2])
                primes.Add(i);

            if (!prime[i / 2] || i > sqrt)
                continue;

            for (var j = i * i; j < MaxN; j += 2 * i)
                prime[j / 2] = false;
        }
    }

    public int CountPrimes(int n) => primes.BinarySearch(n) switch
    {
        var i when i >= 0 => i,
        var i when i < 0 => ~i,
    };
}