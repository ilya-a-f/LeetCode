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
                var index = indexes.BinarySearch(left);
                var start = index < 0 ? ~index : index;
                var end = BinarySearch(indexes, right + 1);

                if (end - start >= threshold)
                    return arr[i];
            }
        }

        return -1;
    }

    public int BinarySearch(IList<int> arr, int target)
    {
        var left = 0;
        var right = arr.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] >= target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}