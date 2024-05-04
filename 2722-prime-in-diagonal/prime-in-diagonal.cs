public class Solution
{
    public int DiagonalPrime(int[][] nums)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var j = nums.Length - i - 1;
            CheckAsPrime(nums[i][i]);
            CheckAsPrime(nums[j][i]);
        }

        return result;

        void CheckAsPrime(int num)
        {
            if (num != 1 && num > result)
            {
                for (var i = 2; i * i <= num; i++)
                    if (num % i == 0)
                        return;

                result = num;
            }
        }
    }
}