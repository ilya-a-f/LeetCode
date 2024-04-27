public class Solution
{
    public IList<int> Intersection(int[][] nums)
    {
        var result = new Dictionary<int, int>();
        foreach (var arr in nums)
        foreach (var num in arr)
        {
            result.TryAdd(num, 0);
            result[num] += 1;
        }

        return result.Where(kv => kv.Value == nums.Length).Select(kv => kv.Key).Order().ToList();
    }
}