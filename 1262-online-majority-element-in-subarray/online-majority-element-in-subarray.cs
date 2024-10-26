public class MajorityChecker
{
    int[] arr = [];
    Dictionary<int, List<int>> elements = new();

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
        var probes = new HashSet<int>();
        //Console.WriteLine($"Query from {left} to {right} with threshold={threshold}");
        var count = 10;

        while (count --> 0)
        {
            var i = Random.Shared.Next(left, right + 1);
            var num = arr[i];
            //Console.WriteLine($"Checking {arr[i]}...");
            if (probes.Add(num))
            {
                var indexes = elements[num];
                //Console.WriteLine(string.Join(", ", indexes));
                var start = BinarySearch(indexes, left);
                var end = BinarySearch(indexes, right + 1);
                //Console.WriteLine($"start={start} end={end} count={end-start}");
                if (end - start >= threshold)
                    return num;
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

/**
 * Your MajorityChecker object will be instantiated and called as such:
 * MajorityChecker obj = new MajorityChecker(arr);
 * int param_1 = obj.Query(left,right,threshold);
 */