public class Solution
{
    public int BestClosingTime(string customers)
    {
        var result = int.MaxValue;
        var minPenalty = int.MaxValue;

        var custSoFar = 0;
        var custTotal = customers.AsSpan().Count('Y');

        for (var i = 0; i <= customers.Length; i++)
        {
            custSoFar += i > 0 && customers[i - 1] == 'Y' ? 1 : 0;
            var penalty = (i - custSoFar) + (custTotal - custSoFar);

            if (penalty < minPenalty)
            {
                minPenalty = penalty;
                result = i;
            }
        }

        return result;
    }
}