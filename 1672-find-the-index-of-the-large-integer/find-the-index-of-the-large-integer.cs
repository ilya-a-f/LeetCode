class Solution
{
    public int GetIndex(ArrayReader reader)
    {
        var left = 0;
        var right = reader.Length() - 1;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            var res = ((right - left + 1) % 2) switch
            {
                0 => reader.CompareSub(left, mid, mid + 1, right),
                1 => reader.CompareSub(left, mid, mid, right),
            };

            if (res >= 0)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}