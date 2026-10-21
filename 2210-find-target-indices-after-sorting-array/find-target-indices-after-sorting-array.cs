public class Solution
{
    public IList<int> TargetIndices(int[] nums, int target)
    {
        var countLT = 0;
        var countEQ = 0;

        foreach (var num in nums)
        {
            countLT += num <  target ? 1 : 0;
            countEQ += num == target ? 1 : 0;
        }

        var result = new int[countEQ];

        for (var i = 0; i < result.Length; i++)
            result[i] = countLT + i;

        return result;
    }
}