public class Solution
{
    public int SumIndicesWithKSetBits(IList<int> nums, int k) =>
        nums.Where((_, i) => int.PopCount(i) == k).Sum();
}