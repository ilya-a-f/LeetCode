public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var sums = new int[n];
        var indices = new int[n];

        for (var i = 0; i < n; i++)
        {
            sums[i] = Sum(nums[i]);
            indices[i] = i;
        }

        Array.Sort(indices, (i, j) =>
            sums[i] != sums[j] ?
            sums[i] -  sums[j] :
            nums[i] -  nums[j]);

        // cycle sort
        for (var i = 0; i < indices.Length; i++)
        {
            while (indices[i] != i)
            {
                var j = indices[i];
                indices[i] = indices[j];
                indices[j] = j;
                result += 1;
            }
        }

        return result;

        static int Sum(int num)
        {
            var sum = 0;

            for (; num > 0; num /= 10)
                sum += num % 10;

            return sum;
        }
    }
}