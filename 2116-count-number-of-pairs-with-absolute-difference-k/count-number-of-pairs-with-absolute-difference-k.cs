public class Solution
{
    public int CountKDifference(int[] nums, int k) =>
    (
        from num1 in nums
        from num2 in nums
        where Math.Abs(num2 - num1) == k
        select 1
    ).Sum() / 2;
}