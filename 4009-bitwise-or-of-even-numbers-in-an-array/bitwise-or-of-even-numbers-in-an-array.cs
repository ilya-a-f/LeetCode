public class Solution
{
    public int EvenNumberBitwiseORs(int[] nums) =>
        nums.Where(int.IsEvenInteger).Aggregate(0, (a, n) => a | n);
}