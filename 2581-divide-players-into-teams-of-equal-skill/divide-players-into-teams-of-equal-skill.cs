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
        Span<int> freq = stackalloc int[max - min + 1];

        foreach (var skill in skills)
        {
            if (freq[target - skill - min] > 0)
            {
                freq[target - skill - min] -= 1;
                result += skill * (target - skill);
            }
            else
            {
                freq[skill - min] += 1;
            }
        }

        return freq.ContainsAnyExcept(0) ? -1 : result;
    }
}