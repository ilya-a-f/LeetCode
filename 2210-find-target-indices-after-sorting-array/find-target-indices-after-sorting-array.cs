public class Solution
{
    public IList<int> TargetIndices(int[] nums, int target) =>
        Enumerable.Range
        (
            nums.Count(num => num < target),
            nums.Count(num => num == target)
        ).ToList();

}