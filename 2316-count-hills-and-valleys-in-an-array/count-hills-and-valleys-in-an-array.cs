public class Solution
{
    public int CountHillValley(int[] nums) =>
        nums.Deduplicate().Triplets().Count(t => t.b < t.a && t.b < t.c || t.b > t.a && t.b > t.c);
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

    public static IEnumerable<(int a, int b, int c)> Triplets(this IEnumerable<int> nums)
    {
        int? prev = null;
        int? prevprev = null;
        
        foreach (var num in nums)
        {
            if (prevprev is not null)
            {
                yield return (prevprev.Value, prev.Value, num);
            }

            prevprev = prev;
            prev = num;
        }
    }
}