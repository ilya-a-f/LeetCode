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

        var result = new int[eq];

        for (var i = 0; i < result.Length; i++)
            result[i] = lt + i;

        return result;
    }
}