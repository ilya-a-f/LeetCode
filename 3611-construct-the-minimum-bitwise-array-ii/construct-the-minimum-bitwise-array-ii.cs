public class Solution
{
    public int[] MinBitwiseArray(IList<int> nums)
    {
        return nums.Select(MinBitwise).ToArray();

        int MinBitwise(int num)
        {
            if (num == 2)
                return -1;

            var res = 0;

            while (num > 0)
            {
                if (int.IsPow2(num + 1))
                {
                    res += num / 2;
                    break;
                }
                else
                {
                    res += 1 << int.Log2(num);
                    num -= 1 << int.Log2(num);
                }
            }

            return res;
        }
    }
}