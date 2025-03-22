public class Solution
{
    public int MaximumGap(int[] nums)
    {
        nums.RadixSort();
        var result = 0;

        for (var i = 1; i < nums.Length; i++)
            result = Math.Max(result, nums[i] - nums[i - 1]);

        return result;
    }
}

public static class Extensions
{
    const int Size = 100;

    public static void RadixSort(this int[] arr)
    {
        var max = arr.Max();
        var buckets = Array.ConvertAll(
            new int[Size], _ => new List<int>());

        for (var r = 1; r <= max; r *= Size)
        {
            foreach (var num in arr)
            {
                var b = num / r % Size;
                buckets[b].Add(num);
            }

            var index = 0;
            foreach (var bucket in buckets)
            foreach (var num in bucket)
                arr[index++] = num;

            Array.ForEach(buckets, bucket => bucket.Clear());
        }
    }
}