public class Solution
{
    public int EvenNumberBitwiseORs(int[] nums) =>
        nums.Aggregate(0, (a, n) => int.IsEvenInteger(n) ? a | n : a);
}