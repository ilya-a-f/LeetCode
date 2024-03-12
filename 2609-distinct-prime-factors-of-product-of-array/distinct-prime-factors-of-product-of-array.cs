public class Solution
{
    public int DistinctPrimeFactors(int[] nums)
    {
        return nums.SelectMany(PrimeFactors).Distinct().Count();
    }

    public IEnumerable<int> PrimeFactors(int num)
    {
        for (var i = 2; i * i <= num; i += 1)
        {
            while (num % i == 0)
            {
                yield return i;
                num /= i;
            }
        }

        if (num > 1)
        {
            yield return num;
        }
    }
}