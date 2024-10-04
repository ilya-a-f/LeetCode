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

        var teams = 0;
        var result = 0L;
        var target = min + max;
        var freq = new int[max - min + 1];

        foreach (var skill in skills)
        {
            if (freq[target - skill - min] > 0)
            {
                teams += 1;
                freq[target - skill - min] -= 1;
                result += skill * (target - skill);
            }
            else
            {
                freq[skill - min] += 1;
            }
        }

        return teams == skills.Length / 2 ? result : -1;
    }
}