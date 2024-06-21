public class Solution
{
    public int MaxSatisfied(int[] customers, int[] grumpy, int minutes)
    {
        var byDefault = 0;
        var additional = 0;
        var maxAdditional = 0;

        for (var i = 0; i < customers.Length; i++)
        {
            if (grumpy[i] == 0)
                byDefault += customers[i];

            if (grumpy[i] == 1)
                additional += customers[i];

            if (i - minutes >= 0 && grumpy[i - minutes] == 1)
                additional -= customers[i - minutes];

            maxAdditional = Math.Max(additional, maxAdditional);
        }

        return byDefault + maxAdditional;
    }
}