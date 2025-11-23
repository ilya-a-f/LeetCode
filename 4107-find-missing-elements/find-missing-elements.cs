public class Solution
{
    public IList<int> FindMissingElements(int[] nums)
    {
        var res = new List<int>();
        var set = nums.ToHashSet();
        var min = nums.Min();
        var max = nums.Max();

        for (var num = min; num <= max; num++)
        {
            if (!set.Contains(num))
                res.Add(num);
        }

        return res;
    }
}