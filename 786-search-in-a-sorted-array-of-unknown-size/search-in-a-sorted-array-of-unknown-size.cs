class Solution
{
    public int Search(ArrayReader reader, int target)
    {
        var left = 0;
        var right = 1;

        while (reader.Get(right) <= target)
        {
            left = right;
            right *= 2;
        }

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            var value = reader.Get(mid);

            if (value < target)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return reader.Get(left) == target ? left : -1;
    }
}