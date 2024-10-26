public class MajorityChecker
{
    int[] arr = [];
    Dictionary<int, List<int>> elements = new();
    const int ProbeCount = 20;

    public MajorityChecker(int[] arr)
    {
        this.arr = arr;

        for (var i = 0; i < arr.Length; i++)
        {
            if (!elements.TryGetValue(arr[i], out var indexes))
                elements[arr[i]] = indexes = new();
            
            indexes.Add(i);
        }        
    }
    
    public int Query(int left, int right, int threshold)
    {
        var count = ProbeCount;
        var probes = new HashSet<int>();

        while (count --> 0)
        {
            var i = Random.Shared.Next(left, right + 1);

            if (probes.Add(arr[i]))
            {
                var indexes = elements[arr[i]];
                var start = indexes.BinarySearch(left);
                var end = indexes.BinarySearch(right);
                start = start < 0 ? ~start : start;
                end = Math.Abs(end + 1);

                if (end - start >= threshold)
                    return arr[i];
            }
        }

        return -1;
    }
}