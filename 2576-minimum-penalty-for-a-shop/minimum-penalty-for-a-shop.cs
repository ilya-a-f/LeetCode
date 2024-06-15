public class Solution
{
    public int BestClosingTime(string customers)
    {
        var custTotal = customers.AsSpan().Count('Y');
        var minPenalty = int.MaxValue;
        var result = int.MaxValue;
        var custSoFar = 0;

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