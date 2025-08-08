public class Solution
{
    public int MaxSumTwoNoOverlap(int[] nums, int firstLen, int secondLen)
    {
        var option1 = Option(firstLen, secondLen);
        var option2 = Option(secondLen, firstLen);
        return Math.Max(option1, option2);

        int Option(int leftLen, int rightLen)
        {
            int leftMax = 0, result = 0;
            int leftSum = 0, rightSum = 0;
            int bothLen = leftLen + rightLen;

            for (var i = 0; i < nums.Length; i++)
            {
                rightSum += nums[i];

                if (i - rightLen >= 0)
                {
                    rightSum -= nums[i - rightLen];
                    leftSum += nums[i - rightLen];
                }

                if (i - bothLen + 1 >= 0)
                {
                    leftMax = Math.Max(leftSum, leftMax);
                    result = Math.Max(rightSum + leftMax, result);
                    leftSum -= nums[i - bothLen + 1];
                }
            }

            return result;
        }
    }
}