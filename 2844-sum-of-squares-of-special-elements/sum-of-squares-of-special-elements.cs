public class Solution
{
    public int SumOfSquares(int[] nums) => nums
        .Where((num, i) => nums.Length % (i + 1) == 0)
        .Sum(num => num * num);
}