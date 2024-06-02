public class LUPrefix
{
    readonly List<int> uploaded = new();

    public LUPrefix(int n)
    {
        uploaded.EnsureCapacity(n);
    }

    public void Upload(int video)
    {
        var index = ~uploaded.BinarySearch(video);
        uploaded.Insert(index, video);
    }

    public int Longest()
    {
        var left = 0;
        var right = uploaded.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (uploaded[mid] > mid + 1)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}