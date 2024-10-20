public class Solution
{
    public int[] MinBitwiseArray(IList<int> nums)
    {
        return nums.Select(MinBitwise).ToArray();

        int MinBitwise(int num)
        {
            var c = int.TrailingZeroCount(~num);
            return c == 0 ? -1 : num ^ 1 << --c;
        }
    }
}