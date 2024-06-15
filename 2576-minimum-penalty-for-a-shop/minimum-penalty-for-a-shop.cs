public class Solution
{
    public int BestClosingTime(string customers)
    {
        var result = 0;
        var minPenalty = 0;
        var penalty = 0;

        for (var i = 1; i <= customers.Length; i++)
        {
            penalty += customers[i - 1] == 'Y' ? -1 : +1;

            if (minPenalty > penalty)
            {
                minPenalty = penalty;
                result = i;
            }
        }

        return result;
    }
}