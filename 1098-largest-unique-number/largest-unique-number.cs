public class Solution
{
    public int LargestUniqueNumber(int[] nums)
    {
        var unique = new SortedSet<int>();
        var visited = new HashSet<int>();

        foreach (var num in nums)
        {
            if (visited.Add(num))
                unique.Add(num);
            else
                unique.Remove(num);
        }

        return unique.Any() ? unique.Max() : -1;
    }

}