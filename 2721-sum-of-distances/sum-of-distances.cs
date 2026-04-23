using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public record struct Item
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
            ref var item = ref GetValueRefOrAddDefault(
                dict, nums[index], out var exists);

            var dist = index * item.Count - item.Total;
            result[index] += Math.Abs(dist);
            item.Total += index;
            item.Count += 1;
        }
    }
}