public class Solution
{
    public int[] SeparateDigits(int[] nums) =>
    (
        from num in nums
        from c in num.ToString()
        select c - '0'
    ).ToArray();
}