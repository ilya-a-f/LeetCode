public class MajorityChecker
{
    const int ProbeCount = 20;

    int[] arr;
    Dictionary<int, List<int>> positions;

    public MajorityChecker(int[] arr)
    {
        this.arr = arr;
        this.positions = new();

        for (var i = 0; i < arr.Length; i++)
        {
            positions.TryAdd(arr[i], new());
            positions[arr[i]].Add(i);
        }
    }

    public int Query(int left, int right, int threshold)
    {
        var probes = new HashSet<int>();

        for (var count = ProbeCount; count > 0; count--)
        {
            var i = Random.Shared.Next(left, right + 1);

            if (probes.Add(arr[i]))
            {
                var indices = positions[arr[i]];
                
                if (indices.Count < threshold)
                    continue;

                var start = indices.BinarySearch(left);
                var end = indices.BinarySearch(right);
                start = start < 0 ? ~start : start;
                end = Math.Abs(end + 1);

                if (end - start >= threshold)
                    return arr[i];
            }
        }

        return -1;
    }
}