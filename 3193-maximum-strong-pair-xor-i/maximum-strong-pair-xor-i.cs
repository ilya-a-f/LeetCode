public class Solution
{
    public int MaximumStrongPairXor(int[] nums) =>
    (
        from num1 in nums
        from num2 in nums
        where Math.Abs(num1 - num2) <= Math.Min(num1, num2)
        select num1 ^ num2
    ).Max();
}