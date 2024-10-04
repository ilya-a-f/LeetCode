public class Solution
{
    public long DividePlayers(int[] skills)
    {
        var min = int.MaxValue;
        var max = int.MinValue;

        foreach (var skill in skills)
        {
            min = Math.Min(min, skill);
            max = Math.Max(max, skill);
        }

        var result = 0L;
        var target = min + max;
        var freq = new int[max + 1];

        foreach (var skill in skills)
        {
            if (freq[target - skill] > 0)
            {
                freq[target - skill] -= 1;
                result += skill * (target - skill);
            }
            else
                freq[skill] +=1;
        }

        return freq.All(f => f == 0) ? result : -1;
    }
}