public class Solution
{
    public int MaximumStrongPairXor(int[] nums)
    {
        var result = 0;

        foreach (var num1 in nums)
        foreach (var num2 in nums)
            if (Math.Abs(num1 - num2) <= Math.Min(num1, num2) && (num1 ^ num2) > result)
                result = num1 ^ num2;

        return result;        
    }
}