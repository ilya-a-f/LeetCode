public class Solution
{
    public IList<int> Intersection(int[][] nums)
    {
        var set = nums[0].ToHashSet();

        foreach (var num in nums.Skip(1))
            set.IntersectWith(num);

        return set.Order().ToList();
    }
}