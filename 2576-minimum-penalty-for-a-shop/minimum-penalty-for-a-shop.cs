public class Solution
{
    public int BestClosingTime(ReadOnlySpan<char> customers)
    {
        var totalY = customers.Count('Y');
        var result = int.MaxValue;
        var minPenalty = int.MaxValue;

        var countY = 0;
        var countN = 0;

        for (var i = 0; i <= customers.Length; i++)
        {
            var penalty = countN + (totalY - countY);

            //Console.WriteLine($"i={i} countY={countY} countN={countN} totalY={totalY} penalty={penalty} minPenalty={minPenalty}");

            if (penalty < minPenalty)
            {
                minPenalty = penalty;
                result = i;
            }

            if (i < customers.Length)
            {
                countY += customers[i] == 'Y' ? 1 : 0;
                countN += customers[i] == 'N' ? 1 : 0;
            }
        }

        return result;
    }
}