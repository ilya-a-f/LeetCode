public class Solution
{
    public int[] SeparateDigits(int[] nums) =>
    (
        from num in nums
        let n = (int)Math.Log10(num) + 1
        let digits =
            from i in Enumerable.Range(1, n)
            select (num / (int)Math.Pow(10, n - i)) % 10
        from digit in digits
        select digit
    ).ToArray();
}