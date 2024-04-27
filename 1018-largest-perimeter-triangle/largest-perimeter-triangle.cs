public class Solution
{
    public int LargestPerimeter(int[] nums)
    {
        Array.Sort(nums, (a, b) => b.CompareTo(a));
        return nums.Zip(nums.Skip(1), nums.Skip(2))
            .Where(t => t.First < t.Second + t.Third)
            .Select(t => t.First + t.Second + t.Third)
            .DefaultIfEmpty(0)
            .Max();
    }
}