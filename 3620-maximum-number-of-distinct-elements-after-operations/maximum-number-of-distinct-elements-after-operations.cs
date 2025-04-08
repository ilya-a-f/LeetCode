public class Solution
{
    public int MaxDistinctElements(int[] nums, int k)
    {
        Array.Sort(nums);
        var prev = int.MinValue;
        var distinct = new HashSet<int>();

        foreach (var num in nums)
        {
            var next = Math.Max(prev + 1, num - k);

            if (next <= num + k)
                distinct.Add(prev = next);
        }

        return distinct.Count;
    }
}