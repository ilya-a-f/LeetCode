public class Solution
{
    public long ZeroFilledSubarray(int[] nums)
    {
        var zeros = 0L;
        return nums.Sum(num => num == 0 ? zeros += 1 : zeros = 0);
    }
}