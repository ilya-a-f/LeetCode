public class Solution
{
    public int[] SumEvenAfterQueries(int[] nums, int[][] queries)
    {
        var sumEven = 0;

        foreach (var num in nums)
        {
            if (int.IsEvenInteger(num))
                sumEven += num;
        }

        return Array.ConvertAll(queries, q =>
        {
            var (val, index) = (q[0], q[1]);

            if (int.IsEvenInteger(nums[index]))
                sumEven -= nums[index];

            nums[index] += val;

            if (int.IsEvenInteger(nums[index]))
                sumEven += nums[index];

            return sumEven;
        });
    }
}