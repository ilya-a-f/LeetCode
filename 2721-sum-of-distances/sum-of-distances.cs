public class Solution
{
    record Item
    {
        public long IndexSum { get; set; }
        public long Count { get; set; }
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
            DistanceToIndex(i, dictL);
            DistanceToIndex(j, dictR);
        }

        return result;

        void DistanceToIndex(int index, Dictionary<int, Item> dict)
        {
            if (!dict.TryGetValue(nums[index], out var item))
                dict[nums[index]] = item = new();

            var val = index * item.Count - item.IndexSum;
            result[index] += Math.Abs(val);
            item.IndexSum += index;
            item.Count += 1;
        }
    }
}