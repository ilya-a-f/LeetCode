public class Solution
{
    public int EvenNumberBitwiseORs(int[] nums) => nums
        .Where(int.IsEvenInteger)
        .DefaultIfEmpty(0)
        .Aggregate((a, n) => a | n);
}