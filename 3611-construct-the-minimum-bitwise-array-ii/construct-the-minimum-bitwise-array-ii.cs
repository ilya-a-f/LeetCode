public class Solution
{
    public int[] MinBitwiseArray(IList<int> nums)
    {
        return nums.Select(MinBitwise).ToArray();

        int MinBitwise(int num)
        {
            if (num == 2)
                return -1;

            for (var i = 1; i < 31; i++)
                if ((num & 1 << i) == 0)
                    return num ^ 1 << i - 1;
            
            return -1;
        }
    }
}