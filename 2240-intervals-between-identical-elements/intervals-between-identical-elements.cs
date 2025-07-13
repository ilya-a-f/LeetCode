public class Solution
{
    record Item
    {
        public long Count { get; set; }
        public long Total { get; set; }
    }

    public long[] GetDistances(int[] arr)
    {
        var n = arr.Length;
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
            if (!dict.TryGetValue(arr[index], out var item))
                dict[arr[index]] = item = new();

            var val = index * item.Count - item.Total;
            result[index] += Math.Abs(val);
            item.Total += index;
            item.Count += 1;
        }
    }
}