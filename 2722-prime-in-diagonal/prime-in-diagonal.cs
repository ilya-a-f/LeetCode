public class Solution
{
    public int DiagonalPrime(int[][] nums)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var j = nums.Length - i - 1;
            result = Math.Max(result, Prime(nums[i][i]));
            result = Math.Max(result, Prime(nums[j][i]));
        }

        return result;
    }

    public int Prime(int num)
    {
        if (num == 1)
            return 0;

        for (var i = 2; i <= (int)Math.Sqrt(num); i++)
            if (num % i == 0)
                return 0;

        return num;
    }
}