public class Solution
{
    public long ZeroFilledSubarray(int[] nums, long zeros = 0) =>
        nums.Sum(num => num == 0 ? zeros += 1 : zeros = 0);
}