public class Solution
{
    public int NumRabbits(int[] answers)
    {
        var result = 0;
        var groups = new Dictionary<int, int>();

        foreach (var answer in answers)
        {
            var group = answer + 1;

            if (groups.TryAdd(group, 0))
                result += group;

            if (++groups[group] == group)
                groups.Remove(group);
        }

        return result;
    }
}