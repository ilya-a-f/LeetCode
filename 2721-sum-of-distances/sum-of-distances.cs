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
        var dictL = new Dictionary<int, Item>();
        var dictR = new Dictionary<int, Item>();

        for (var i = 0; i < n; i++)
        {
            var j = n - i - 1;
            AddIndex(dictL, i);
            AddIndex(dictR, j);
        }

        return result;

        void AddIndex(Dictionary<int, Item> dict, int index)
        {
            if (!dict.TryGetValue(nums[index], out var item))
                dict[nums[index]] = item = new();

            result[index] += Math.Abs(item.Sum - index * item.Cnt);
            item.Sum += index;
            item.Cnt += 1;
        }
    }
}