public class Solution
{
    record Item
    {
        public long Sum { get; set; }
        public long Cnt { get; set; }
    }

    public long[] Distance(int[] nums)
    {
        var n = nums.Length;
        var result = new long[n];
        var dict = new Dictionary<int, Item>();
        var dictR = new Dictionary<int, Item>();

        for (var i = 0; i < n; i++)
        {
            if (!dict.TryGetValue(nums[i], out var itemL))
                dict[nums[i]] = itemL = new();

            result[i] += i * itemL.Cnt - itemL.Sum;
            itemL.Sum += i;
            itemL.Cnt += 1;
        }

        dict.Clear();

        for (var j = n - 1; j >= 0; j--)
        {
            if (!dict.TryGetValue(nums[j], out var itemR))
                dict[nums[j]] = itemR = new();

            result[j] += itemR.Sum - j * itemR.Cnt;
            itemR.Sum += j;
            itemR.Cnt += 1;
        }

        return result;
    }
}