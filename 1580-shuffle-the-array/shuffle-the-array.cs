public class Solution
{
    public int[] Shuffle(int[] nums, int n) =>
        Enumerable.Range(0, n).SelectMany(i => new int[] { nums[i], nums[i + n] }).ToArray();
}