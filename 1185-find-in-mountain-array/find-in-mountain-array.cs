class Solution
{
    public int FindInMountainArray(int target, MountainArray arr)
    {
        var length = arr.Length();
        var middle = BinarySearch(0, length - 1,  i => arr.Get(i) > arr.Get(i + 1));
        var indexL = BinarySearch(0, middle,      i => arr.Get(i) >= target);
        var indexR = BinarySearch(middle, length, i => arr.Get(i) <= target);

        if (indexL < length && arr.Get(indexL) == target)
            return indexL;

        if (indexR < length && arr.Get(indexR) == target)
            return indexR;

        return -1;
    }

    private static int BinarySearch(int left, int right, Predicate<int> predicate)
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