public class Solution
{
    public int RangeBitwiseAnd(int left, int right)
    {
        var result = 0;

        for (var i = 31; i >= 0; i--)
        {
            var mask = 1 << i;

            if ((left & mask) == (right & mask))
            {
                result |= left & mask;
            }
            else
            {
                break;
            }
        }

        return result;
    }
}