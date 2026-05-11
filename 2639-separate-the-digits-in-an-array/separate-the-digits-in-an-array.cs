public class Solution
{
    public int[] SeparateDigits(int[] nums) =>
    (
        from num in nums
        from digit in num.ToString()
        select digit - '0'
    ).ToArray();
}