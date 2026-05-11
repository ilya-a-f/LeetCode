public class Solution
{
    public int[] SeparateDigits(int[] nums) =>
    [..
        from num in nums
        from digit in $"{num}"
        select digit - '0'
    ];
}