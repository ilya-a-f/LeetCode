public class Solution
{
    static List<int> primes = new(Enumerable.Range(0, 1000).Where(IsPrimeOrZero));

    public bool PrimeSubOperation(int[] nums)
    {
        var prev = 0;

        foreach (var num in nums)
        {
            Console.WriteLine(num);
            if (num <= prev)
                return false;

            var index = primes.BinarySearch(num - prev);
            index = index < 0 ? ~index : index;
            prev = num - primes[index - 1];
        }

        return true;
    }

    static bool IsPrimeOrZero(int num)
    {
        for (var i = 2; i <= (int)Math.Sqrt(num); i++)
            if (num % i == 0)
                return false;

        return num != 1;
    }
}