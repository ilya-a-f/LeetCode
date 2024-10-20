public class Solution
{
    public int[] MinBitwiseArray(IList<int> nums)
    {
        return nums.Select(num =>
        {
            for (var i = 0; i <= num; i++)
                if ((i | i + 1) == num)
                    return i;

            return -1;
        }).ToArray();
    }
}