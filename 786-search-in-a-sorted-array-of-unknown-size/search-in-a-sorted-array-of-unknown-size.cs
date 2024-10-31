class Solution
{
    public int Search(ArrayReader reader, int target)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var value = reader.Get(mid);

            if (value < target)
                left = mid + 1;
            else
                right = mid;
        }

        return reader.Get(left) == target ? left : -1;
    }
}