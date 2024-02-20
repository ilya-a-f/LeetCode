public class Solution
{
    public int MissingNumber(int[] nums)
    {
        var n = nums.Length;
        var sum1 = nums.Sum();
        var sum2 = n * (n + 1) / 2;
        return sum2 - sum1;        
    }
}