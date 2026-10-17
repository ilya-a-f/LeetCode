public class Solution
{
    static readonly IComparer<int> comparer =
        Comparer<int>.Create((a, b) =>
        {
            var sumA = SumOfDigits(a);
            var sumB = SumOfDigits(b);
            return sumA != sumB ? sumA - sumB : a - b;
        });

    public int MinSwaps(int[] nums)
    {
        var result = 0;
        var indices = Enumerable.Range(0, nums.Length).ToArray();
        var keys = Array.ConvertAll(nums, num => (SumOfDigits(num), num));

        Array.Sort(keys, indices);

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