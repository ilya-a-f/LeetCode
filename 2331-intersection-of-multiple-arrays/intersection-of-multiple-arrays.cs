public class Solution
{
    public IList<int> Intersection(int[][] nums) => nums
        .SelectMany(num => num)
        .GroupBy(num => num)
        .Where(gr => gr.Count() == nums.Length)
        .Select(gr => gr.Key)
        .Order()
        .ToList();
}