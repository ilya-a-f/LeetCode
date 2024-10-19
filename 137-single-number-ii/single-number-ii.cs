public class Solution
{
    public int SingleNumber(int[] nums)
    {
        var result = 0;

        for (var i = 0; i < sizeof(int) * 8; i++)
        {
            var sum = nums.Sum(n => n >> i & 1);
            if (sum % 3 != 0)
                result |= 1 << i;
        }

        return result;
    }
}