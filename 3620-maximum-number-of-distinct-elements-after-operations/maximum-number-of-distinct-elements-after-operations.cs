public class Solution
{
    public int MaxDistinctElements(int[] nums, int k)
    {
        var distinct = new SortedSet<int>([int.MinValue]);

        foreach (var num in nums.Order())
        {
            var next = Math.Max(distinct.Max + 1, num - k);
            if (next <= num + k)
                distinct.Add(next);
        }

        return distinct.Count - 1;
    }
}