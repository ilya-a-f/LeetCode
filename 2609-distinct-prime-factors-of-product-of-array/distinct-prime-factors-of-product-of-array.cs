public class Solution
{
    public int DistinctPrimeFactors(int[] nums)
    {
        return nums.SelectMany(PrimeFactors).Distinct().Count();
    }

    public IEnumerable<int> PrimeFactors(int num)
    {
        var div = 2;

        while (num != 1)
        {
            while (num % div == 0)
            {
                yield return div;
                num /= div;
            }

            div += 1;
        }
    }
}