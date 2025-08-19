public class Solution
{
    long zeros = 0;

    public long ZeroFilledSubarray(int[] nums) =>
        nums.Sum(num => num == 0 ? zeros += 1 : zeros = 0);
}