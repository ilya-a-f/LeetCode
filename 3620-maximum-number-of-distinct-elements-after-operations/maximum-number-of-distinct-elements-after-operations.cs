public class Solution
{
    public int MaxDistinctElements(int[] nums, int k)
    {
        var distinct = new HashSet<int>();
        var prev = int.MinValue;

        foreach (var num in nums.Order())
        {
            var next = Math.Max(prev + 1, num - k);

            if (next <= num + k)
                distinct.Add(prev = next);
        }

        return distinct.Count;
    }
}