public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;
        Span<int> flip = stackalloc int[3];

        for (var i = 0; i < nums.Length; i++)
        {
            flip[0] = nums[i] ^ flip[1] ^ flip[2] ^ 1;
            result += flip[0];

            flip[2] = flip[1];
            flip[1] = flip[0];
        }

        return (flip[1] | flip[2]) != 0 ? -1 : result;
    }
}