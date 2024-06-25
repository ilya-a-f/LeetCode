public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;
        int flip0 = 0, flip1 = 0, flip2 = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            flip0 = nums[i] ^ flip1 ^ flip2 ^ 1;
            result += flip0;

            flip2 = flip1;
            flip1 = flip0;
        }

        return (flip1 | flip2) != 0 ? -1 : result;
    }
}