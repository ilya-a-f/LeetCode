public class Solution
{
    public long DividePlayers(int[] skills)
    {
        var result = 0L;
        var target = skills.Min() + skills.Max();
        var dict = new Dictionary<int, int>();

        foreach (var skill in skills)
        {
            if (dict.GetValueOrDefault(target - skill) > 0)
            {
                dict[target - skill] -= 1;
                result += skill * (target - skill);
            }
            else
                dict[skill] = dict.GetValueOrDefault(skill) + 1;            
        }

        return dict.All(kv => kv.Value == 0) ? result : -1;
    }
}