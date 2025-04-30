public class Solution
{
    public int FindNumbers(int[] nums) =>
    (
        from num in nums
        let digits = (int)Math.Log10(num) + 1
        where int.IsEvenInteger(digits)
        select num
    ).Count();
}