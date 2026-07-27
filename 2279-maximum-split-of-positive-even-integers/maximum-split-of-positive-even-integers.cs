public class Solution
{
    public IList<long> MaximumEvenSplit(long finalSum)
    {
        if (long.IsOddInteger(finalSum))
            return [];

        var result = new List<long>();

        for (var num = 2L; num <= finalSum; num += 2)
        {
            result.Add(num);
            finalSum -= num;
        }

        result[^1] += finalSum;
        return result;
    }
}