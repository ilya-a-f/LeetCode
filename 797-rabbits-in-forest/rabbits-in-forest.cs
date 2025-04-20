public class Solution
{
    public int NumRabbits(int[] answers)
    {
        var result = 0;
        var dict = new Dictionary<int, int>();

        foreach (var answer in answers)
        {
            var group = answer + 1;

            if (dict.TryAdd(group, 0))
                result += group;

            if (++dict[group] == group)
                dict.Remove(group);
        }

        return result;
    }
}