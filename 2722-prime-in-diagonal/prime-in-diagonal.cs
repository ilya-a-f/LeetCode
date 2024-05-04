public class Solution
{
    static Dictionary<int, bool> primes = new();

    public int DiagonalPrime(int[][] nums)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var j = nums.Length - i - 1;
            result = CheckAsPrime(nums[i][i], result);
            result = CheckAsPrime(nums[j][i], result);
        }

        return result;
    }

    public int CheckAsPrime(int num, int result)
    {
        if (num <= result)
            return result;

        if (!primes.TryGetValue(num, out var isPrime))
            isPrime = primes[num] = IsPrime(num);

        return isPrime ? Math.Max(result, num) : result;
    }

    public static bool IsPrime(int num)
    {
        if (num == 1)
            return false;

        for (var i = 2; i <= (int)Math.Sqrt(num); i++)
            if (num % i == 0)
                return false;

        return true;
    }
}