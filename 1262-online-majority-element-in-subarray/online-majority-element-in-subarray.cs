public class MajorityChecker
{
    int[] arr = [];
    Dictionary<int, List<int>> elements = new();
    const int ProbeCount = 20;

    public MajorityChecker(int[] arr)
    {
        for (var i = 0; i < arr.Length; i++)
        {
            elements[arr[i]] = elements.GetValueOrDefault(arr[i]) ?? new();
            elements[arr[i]].Add(i);
        }

        this.arr = arr;
    }
    
    public int Query(int left, int right, int threshold)
    {
        var probes = new HashSet<int>();

        for (var count = ProbeCount; count > 0; count--)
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