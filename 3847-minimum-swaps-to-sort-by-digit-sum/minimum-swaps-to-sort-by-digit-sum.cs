public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var result = 0;
        var indices = Enumerable
            .Range(0, nums.Length)
            .OrderBy(i => (SumOfDigits(nums[i]), nums[i]))
            .ToArray();

        for (var i = 0; i < indices.Length;)
        {
            var j = indices[i];

            if (indices[i] == indices[j])
            {
                i++;
                continue;
            }

            result += 1;
            var tmp = indices[i];
            indices[i] = indices[j];
            indices[j] = tmp;
        }

        return result;

        static int SumOfDigits(int num)
        {
            var sum = 0;

            for (; num > 0; num /= 10)
                sum += num % 10;

            return sum;
        }
    }
}