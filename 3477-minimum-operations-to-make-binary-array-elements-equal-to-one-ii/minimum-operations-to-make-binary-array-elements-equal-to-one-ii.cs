public class Solution
{
    public int MinOperations(int[] nums)
    {
        var flips = 0;

        for (var i = 0; i < nums.Length; i++)
            flips += (nums[i] + flips + 1) % 2;

        return flips;        
    }
}