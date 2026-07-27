public class Solution
{
    public IList<long> MaximumEvenSplit(long finalSum)
    {
        var result = new List<long>();

        if (long.IsOddInteger(finalSum))
            return result;

        for (var num = 2L; num <= finalSum; num += 2)
        {
            finalSum -= num;
            result.Add(num);
        }

        result[^1] += finalSum;
        return result;
    }
}