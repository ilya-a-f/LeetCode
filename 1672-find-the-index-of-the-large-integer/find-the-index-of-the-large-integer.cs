class Solution
{
    public int GetIndex(ArrayReader reader)
    {
        var left = 0;
        var right = reader.Length() - 1;

        while (left < right)
        {
            var (mid, rem) = int.DivRem(left + right, 2);

            var res = (rem & 1) switch
            {
                0 => reader.CompareSub(left, mid, mid, right),
                1 => reader.CompareSub(left, mid, mid + 1, right),
            };

            if (res < 0)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}