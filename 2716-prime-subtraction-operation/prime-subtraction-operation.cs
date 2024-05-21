public class Solution
{
    static List<int> primes = new(Enumerable.Range(1, 1000).Where(IsPrime));

    public bool PrimeSubOperation(int[] nums)
    {
        var prev = 0;

        //Console.WriteLine(string.Join(",", primes.Take(10)));

        foreach (ref var num in nums.AsSpan())
        {
            if (num <= prev)
                return false;

            var index = FindPrime(num - prev);
            if (index != -1)
                num -= primes[index];
            
            //Console.WriteLine($"prev={num} num={num} index={index}");

            prev = num;
        }

        return true;
    }

    public int FindPrime(int num)
    {
        var left = 0;
        var right = primes.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var prime = primes[mid];
            if (primes[mid] >= num)
                right = mid;
            else
                left = mid + 1;
        }

        return left - 1;
    }

    static bool IsPrime(int num)
    {
        if (num == 1)
            return false;

        for (var i = 2; i <= (int)Math.Sqrt(num); i++)
            if (num % i == 0)
                return false;

        return true;
    }
}