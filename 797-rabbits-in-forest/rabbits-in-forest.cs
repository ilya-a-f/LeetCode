public class Solution
{
    public int NumRabbits(int[] answers)
    {
        var result = 0;
        var dict = new Dictionary<int, int>();

        foreach (var answer in answers)
        {
            var group = answer + 1;
            dict.TryAdd(group, 0);

            if (++dict[group] == group)
            {
                dict[group] = 0;
                result += group;
            }
        }

        result += dict.Sum(kv => kv.Value != 0 ? kv.Key : 0);
        return result;
    }
}