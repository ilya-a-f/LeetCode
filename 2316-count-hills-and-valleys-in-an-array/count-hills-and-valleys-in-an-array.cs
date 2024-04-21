public class Solution
{
    public int CountHillValley(int[] nums) => nums
        .Deduplicate()
        .Triplewise()
        .Count(t => IsHill(t) || IsValley(t));

    public bool IsHill((int left, int mid, int right) t) =>
        t.mid > t.left && t.mid > t.right;

    public bool IsValley((int left, int mid, int right) t) =>
        t.mid < t.left && t.mid < t.right;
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

    public static IEnumerable<(int, int, int)> Triplewise(this IEnumerable<int> nums)
    {
        int? prev = null;
        int? prevprev = null;

        foreach (var num in nums)
        {
            if (prevprev is not null && prev is not null)
                yield return (prevprev.Value, prev.Value, num);

            prevprev = prev;
            prev = num;
        }
    }
}