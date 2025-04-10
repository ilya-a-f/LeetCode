public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;
        var prev = nums[0];

        foreach (var num in nums)
            if (prev != (prev = num))
                result += 1;

        return result;
    }
}