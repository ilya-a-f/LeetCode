class Solution
{
    public int GetIndex(ArrayReader reader)
    {
        var left = 0;
        var right = reader.Length() - 1;

        while (left < right)
        {
            var (mid, rem) = int.DivRem(left + right, 2);

            var res = int.IsOddInteger(rem) switch
            {
                true  => reader.CompareSub(left, mid, mid + 1, right),
                false => reader.CompareSub(left, mid, mid, right),
            };

            if (res >= 0)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}