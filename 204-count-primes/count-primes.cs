public class Solution
{
    const int MaxN = 5 * 1_000_000;
    static List<int> primes = new();

    static Solution()
    {
        var array = new BitArray(MaxN + 1);
        var limit = (int)Math.Sqrt(MaxN);

        for (var i = 2; i <= MaxN; i++)
        {
            if (array[i] == false)
            {
                primes.Add(i);

                if (i <= limit)
                {
                    for (var j = i * i; j < MaxN; j += i)
                        array[j] = true;
                }
            }
        }

        //Console.WriteLine(primes.Count);
        //Console.WriteLine(string.Join(",", primes.Take(100)));
    }

    public int CountPrimes(int n) => primes.BinarySearch(n) switch
    {
        var i when i >= 0 => i,
        var i when i < 0 => ~i,
    };
}