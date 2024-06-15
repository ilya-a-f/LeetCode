public class Solution
{
    public int BestClosingTime(ReadOnlySpan<char> customers)
    {
        var result = 0;
        var totalY = customers.Count('Y');
        var minPenalty = totalY;

        var countY = customers[0] == 'Y' ? 1 : 0;

        for (var i = 0; i < customers.Length; i++)
        {
            countY += customers[i] == 'Y' ? 1 : 0;

            var penalty = (i + 1 - countY) + (totalY - countY);

            if (penalty < minPenalty)
            {
                minPenalty = penalty;
                result = i + 1;
            }
        }

        return result;
    }
}