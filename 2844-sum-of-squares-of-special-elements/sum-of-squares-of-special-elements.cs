public class Solution
{
    public int SumOfSquares(int[] nums) => nums
        .Where((_, i) => nums.Length % (i + 1) == 0)
        .Sum(num => num * num);
}