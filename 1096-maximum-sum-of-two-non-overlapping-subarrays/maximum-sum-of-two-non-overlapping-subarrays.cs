public class Solution
{
    public int MaxSumTwoNoOverlap(int[] nums, int firstLen, int secondLen)
    {
        var option1 = Option(nums, firstLen, secondLen);
        var option2 = Option(nums, secondLen, firstLen);
        return Math.Max(option1, option2);
    }

    public int Option(int[] nums, int firstLen, int secondLen)
    {
        int firstSum = 0, firstMax = 0;
        int secondSum = 0, totalMax = 0;
        int totalLen = firstLen + secondLen;

        for (var i = 0; i < nums.Length; i++)
        {
            secondSum += nums[i];

            if (i - secondLen >= 0)
            {
                firstSum  += nums[i - secondLen];
                secondSum -= nums[i - secondLen];
            }

            if (i - totalLen >= 0)
            {
                firstSum -= nums[i - totalLen];
            }

            if (i - totalLen + 1 >= 0)
            {
                firstMax = Math.Max(firstMax, firstSum);
                totalMax = Math.Max(totalMax, firstMax + secondSum);
            }
        }

        return totalMax;
    }
}