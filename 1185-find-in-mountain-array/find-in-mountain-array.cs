class Solution
{
    public int FindInMountainArray(int target, MountainArray mountainArr)
    {
        var length = mountainArr.Length();
        var peak = BinarySearch(0, length - 1, i =>
            mountainArr.Get(i) > mountainArr.Get(i + 1));

        var index1 = BinarySearch(0, peak, i => mountainArr.Get(i) >= target);
        var index2 = BinarySearch(peak, length, i => mountainArr.Get(i) <= target);

        if (index1 < length && mountainArr.Get(index1) == target)
            return index1;
        else if (index2 < length && mountainArr.Get(index2) == target)
            return index2;
        else
            return -1;

        int BinarySearch(int left, int right, Predicate<int> predicate)
        {
            while (left < right)
            {
                var mid = left + (right - left) / 2;

                if (predicate(mid))
                    right = mid;
                else
                    left = mid + 1;
            }

            return left;
        }
    }
}