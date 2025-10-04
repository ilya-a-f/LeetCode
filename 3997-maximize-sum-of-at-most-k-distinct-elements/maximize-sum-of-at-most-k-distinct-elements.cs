public class Solution
{
    public int[] MaxKDistinct(int[] nums, int k) =>
        nums.Distinct().OrderDescending().Take(k).ToArray();
}