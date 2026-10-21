public class Solution
{
    public IList<int> TargetIndices(int[] nums, int target)
    {
        var lt = 0;
        var eq = 0;

        foreach (var num in nums)
        {
            lt += num <  target ? 1 : 0;
            eq += num == target ? 1 : 0;
        }

        return Enumerable.Range(lt, eq).ToList();
    }
}