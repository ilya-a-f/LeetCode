public class Solution
{
    public int SumOfUnique(int[] nums) => nums
        .GroupBy(num => num)
        .Where(g => g.Count() == 1)
        .Sum(g => g.Key);
}