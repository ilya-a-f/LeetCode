public class Solution
{
    public int SmallestIndex(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            if (i == SumOfDigits(nums[i]))
                return i;
        }

        return -1;

        int SumOfDigits(int num)
        {
            var sum = 0;

            while (num > 0)
            {
                sum += num % 10;
                num /= 10;
            }

            return sum;
        }
    }
}