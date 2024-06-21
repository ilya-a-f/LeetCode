public class Solution
{
    public int MaxSatisfied(int[] customers, int[] grumpy, int minutes)
    {
        var bydefault = 0;
        var additional = 0;
        var maxAdditional = 0;

        for (var i = 0; i < customers.Length; i++)
        {
            var j = i - minutes;
            bydefault += customers[i] * (1 - grumpy[i]);
            additional += customers[i] * grumpy[i];
            additional -= j >= 0 ? customers[j] * grumpy[j] : 0;
            maxAdditional = Math.Max(additional, maxAdditional);
        }

        return bydefault + maxAdditional;
    }
}