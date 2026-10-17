public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var result = 0;

        var indices = new int[nums.Length];
        for (var i = 0; i < nums.Length; i++)
            indices[i] = i;

        var comparer = Comparer<int>.Create((a, b) =>
        {
            var sumA = SumOfDigits(nums[a]);
            var sumB = SumOfDigits(nums[b]);
            return sumA != sumB ? sumA - sumB : nums[a] - nums[b];
        });

        Array.Sort(indices, comparer);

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