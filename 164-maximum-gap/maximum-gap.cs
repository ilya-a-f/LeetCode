public class Solution
{
    public int MaximumGap(int[] nums)
    {
        Sort(nums);

        var result = 0;
        for (var i = 1; i < nums.Length; i++)
            result = Math.Max(result, nums[i] - nums[i - 1]);

        return result;
    }

    public void Sort(int[] nums)
    {
        var max = nums.Max();
        var len = (int)Math.Log10(max) + 1;
        var buckets = new List<int>[10];
        foreach (ref var bucket in buckets.AsSpan())
            bucket = new();

        for (var i = 0; i < len; i++)
        {
            foreach (var num in nums)
            {
                var r = (int)Math.Pow(10, i);
                var b = num / r % 10;
                buckets[b].Add(num);
            }

            var index = 0;
            foreach (var bucket in buckets)
            foreach (var num in bucket)
                nums[index++] = num;

            Array.ForEach(buckets, bucket => bucket.Clear());
        }
    }
}