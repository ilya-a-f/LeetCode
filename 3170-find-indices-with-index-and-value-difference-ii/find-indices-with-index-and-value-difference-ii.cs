public class Solution
{
    public int[] FindIndices(int[] nums, int indexDifference, int valueDifference)
    {
        var set = new SortedSet<(int Val, int Idx)>();

        for (int i = indexDifference, j = 0; i < nums.Length; i++, j++)
        {
            set.Add((nums[j], j));

            if (Math.Abs(set.Min.Val - nums[i]) >= valueDifference)
                return [i, set.Min.Idx];

            if (Math.Abs(set.Max.Val - nums[i]) >= valueDifference)
                return [i, set.Max.Idx];
        }

        return [-1, -1];
    }
}