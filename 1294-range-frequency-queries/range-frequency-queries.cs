public class RangeFreqQuery
{
    Dictionary<int, List<int>> dict = new();

    public RangeFreqQuery(int[] arr)
    {
        for (var i = 0; i < arr.Length; i++)
        {
            if (!dict.TryGetValue(arr[i], out var indices))
                indices = dict[arr[i]] = new();

            indices.Add(i);
        }

        /*foreach (var (k, l) in dict)
            Console.WriteLine($"k={k} [{string.Join(",", l)}]");
        */
    }
    
    public int Query(int left, int right, int value)
    {
        if (!dict.TryGetValue(value, out var indices))
            return 0;
        
        var start = indices.BinarySearch(left);
        var end = indices.BinarySearch(right);
        start = start < 0 ? ~start : start;
        end = Math.Abs(end + 1);
        return end - start;
    }
}