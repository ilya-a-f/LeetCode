public class Solution
{
    public int EvenNumberBitwiseORs(int[] nums) =>
        nums.Aggregate(0, (a, n) => a | (int.IsEvenInteger(n) ? n : 0));
}