public class Solution
{
    public int BestClosingTime(string customers)
    {
        var result = 0;
        var curPenalty = 0;
        var minPenalty = 0;

        for (var i = 0; i < customers.Length; i++)
        {
            curPenalty += customers[i] == 'Y' ? -1 : +1;

            if (minPenalty > curPenalty)
            {
                minPenalty = curPenalty;
                result = i + 1;
            }
        }

        return result;
    }
}