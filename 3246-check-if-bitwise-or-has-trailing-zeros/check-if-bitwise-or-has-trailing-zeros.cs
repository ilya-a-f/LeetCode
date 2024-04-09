public class Solution
{
    public bool HasTrailingZeros(int[] nums) => nums.Count(int.IsEvenInteger) > 1;
}