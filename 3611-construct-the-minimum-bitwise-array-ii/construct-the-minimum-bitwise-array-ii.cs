public class Solution
{
    public int[] MinBitwiseArray(IList<int> nums)
    {
        return nums.Select(MinBitwise).ToArray();

        int MinBitwise(int num)
        {
            var z = int.TrailingZeroCount(~num);
            return z == 0 ? -1 : num ^ 1 << --z;
        }
    }
}