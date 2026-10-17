public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var sums = new int[n];
        var indices = new int[n];
        var maxSum = 0;

        for (var i = 0; i < n; i++)
        {
            sums[i] = SumOfDigits(nums[i]);
            indices[i] = i;
            if (sums[i] > maxSum) maxSum = sums[i]; // track bound for counting sort buckets
        }

        // Step 1: stable radix sort on actual values -> O(n) instead of O(n log n) comparisons
        indices = RadixSortByValue(indices, nums);

        // Step 2: stable counting sort on digit sums (bounded range ~0-81) -> O(n)
        indices = CountingSortBySum(indices, sums, maxSum);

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

    // Stable counting sort using the bounded digit-sum range as bucket keys
    static int[] CountingSortBySum(int[] indices, int[] sums, int maxSum)
    {
        var n = indices.Length;
        var count = new int[maxSum + 2];

        for (var i = 0; i < n; i++)
            count[sums[indices[i]] + 1]++;
        for (var k = 1; k < count.Length; k++)
            count[k] += count[k - 1];

        var output = new int[n];
        for (var i = 0; i < n; i++)
            output[count[sums[indices[i]]]++] = indices[i];

        return output;
    }

    // Stable LSD radix sort (base 10) on nums values -> O(n * digits), digits is a constant (<=10)
    static int[] RadixSortByValue(int[] indices, int[] nums)
    {
        var n = indices.Length;
        var maxVal = 0;
        for (var i = 0; i < n; i++)
            if (nums[i] > maxVal) maxVal = nums[i];

        var output = indices;
        for (var exp = 1; maxVal / exp > 0; exp *= 10)
        {
            var count = new int[11];
            for (var i = 0; i < n; i++)
                count[(nums[output[i]] / exp % 10) + 1]++;
            for (var k = 1; k < count.Length; k++)
                count[k] += count[k - 1];

            var temp = new int[n];
            for (var i = 0; i < n; i++)
                temp[count[nums[output[i]] / exp % 10]++] = output[i];
            output = temp;
        }

        return output;
    }

    static int SumOfDigits(int num)
    {
        var sum = 0;

        for (; num > 0; num /= 10)
            sum += num % 10;

        return sum;
    }
}