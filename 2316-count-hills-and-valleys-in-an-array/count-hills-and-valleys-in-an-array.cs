public class Solution
{
    public int CountHillValley(int[] nums) => nums
        .Deduplicate()
        .Triplewise()
        .Where(t => IsHill(t) || IsValley(t))
        .Count();

    public bool IsHill(ValueTuple<int, int, int> t) =>
        t.Item2 > t.Item1 && t.Item2 > t.Item3;

    public bool IsValley(ValueTuple<int, int, int> t) =>
        t.Item2 < t.Item1 && t.Item2 < t.Item3;
}

public static class Extensions
{
    public static IEnumerable<int> Deduplicate(this IEnumerable<int> nums)
    {
        int? prev = null;
        
        foreach (var num in nums)
            if (prev != num)
                yield return (prev = num).Value;
    }

    public static IEnumerable<ValueTuple<int, int, int>> Triplewise(this IEnumerable<int> nums)
    {
        int? prev = null;
        int? prevprev = null;
        
        foreach (var num in nums)
        {
            if (prevprev is not null)
                yield return (prevprev.Value, prev.Value, num);

            prevprev = prev;
            prev = num;
        }
    }
}