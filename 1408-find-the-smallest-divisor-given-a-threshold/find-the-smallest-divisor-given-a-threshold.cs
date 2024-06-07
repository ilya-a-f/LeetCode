public class Solution
{
    public int SmallestDivisor(int[] nums, int threshold)
    {
        var left = 1;
        var right = nums.Max();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckDivisor(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        bool CheckDivisor(int divisor)
        {
            //Console.WriteLine($"CheckDivisor {divisor}");
            var sum = 0L;

            foreach (var num in nums)
            {
                //Console.WriteLine($"num={num} div={(num + divisor - 1) / divisor}");
                sum += (num + divisor - 1) / divisor;
            }

            //Console.WriteLine($"sum={sum} res={sum > threshold}");
            return sum <= threshold;
        }
    }
}