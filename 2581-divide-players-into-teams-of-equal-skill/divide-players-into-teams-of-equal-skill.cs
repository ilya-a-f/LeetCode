public class Solution
{
    public long DividePlayers(int[] skills)
    {
        var teams = 0;
        var result = 0L;
        var min = skills.Min();
        var max = skills.Max();
        var target = min + max;
        Span<int> freq = stackalloc int[max - min + 1];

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