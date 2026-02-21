public class Solution
{
    static HashSet<int> primes => [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31];

    public int CountPrimeSetBits(int left, int right) => Enumerable
        .Range(left, right - left + 1)
        .Select(int.PopCount)
        .Count(primes.Contains);
}