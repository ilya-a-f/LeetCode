public class Solution
{
    public IList<int> FindMissingElements(int[] nums)
    {
        var min = nums.Min();
        var max = nums.Max();
        var set = nums.ToHashSet();
        var result = new List<int>();

        for (var i = min; i <= max; i++)
        {
            if (!set.Contains(i))
                result.Add(i);
        }

        return result;
    }
}