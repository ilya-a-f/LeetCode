public class Solution
{
    public record Item
    {
        public long Count { get; set; }
        public long Total { get; set; }
    }

    public long[] Distance(int[] nums)
    {
        var n = nums.Length;
        var result = new long[n];
        var dictL = new Dictionary<int, Item>();
        var dictR = new Dictionary<int, Item>();

        for (var i = 0; i < n; i++)
        {
            var j = n - i - 1;
            CalcDistToIndex(i, dictL);
            CalcDistToIndex(j, dictR);
        }

        return result;

        void CalcDistToIndex(int index, Dictionary<int, Item> dict)
        {
            if (!dict.TryGetValue(nums[index], out var item))
                dict[nums[index]] = item = new();

            var dist = index * item.Count - item.Total;
            result[index] += Math.Abs(dist);
            item.Total += index;
            item.Count += 1;
        }
    }
}