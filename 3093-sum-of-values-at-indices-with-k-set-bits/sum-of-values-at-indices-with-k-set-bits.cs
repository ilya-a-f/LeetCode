public class Solution
{
    public int SumIndicesWithKSetBits(IList<int> nums, int k) =>
        nums.Where((num, i) => int.PopCount(i) == k).Sum();
}