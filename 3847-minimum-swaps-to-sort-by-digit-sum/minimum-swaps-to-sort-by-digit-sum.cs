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
            sums[i] = SumOfDigits(nums[i]);
            indices[i] = i;
        }

        Array.Sort(indices, (a, b) => sums[a] == sums[b]
            ? nums[a] - nums[b] : sums[a] - sums[b]);

        for (var i = 0; i < indices.Length; i++)
        {
            if (indices[i] != i)
            {
                var j = indices[i];
                indices[i] = indices[j];
                indices[j] = j;
                result += 1;
                i -= 1;
            }
        }

        return result;
    }

    static int SumOfDigits(int num)
    {
        var sum = 0;

        while (num > 0)
        {
            (num, var digit) = int.DivRem(num, 10);
            sum += digit;
        }

        return sum;
    }
}