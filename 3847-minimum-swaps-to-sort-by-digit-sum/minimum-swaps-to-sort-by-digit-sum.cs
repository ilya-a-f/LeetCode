public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var result = 0;
        var sums = new int[nums.Length];
        var indices = new int[nums.Length];

        for (var i = 0; i < nums.Length; i++)
        {
            sums[i] = SumOfDigits(nums[i]);
            indices[i] = i;
        }

        Array.Sort(indices, (a, b) => sums[a] == sums[b] ?
            nums[a] - nums[b] : sums[a] - sums[b]);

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
    }

    static int SumOfDigits(int num)
    {
        var sum = 0;

        for (; num > 0; num /= 10)
            sum += num % 10;

        return sum;
    }
}