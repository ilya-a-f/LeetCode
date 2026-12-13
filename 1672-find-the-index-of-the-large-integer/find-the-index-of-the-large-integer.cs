class Solution
{
    public int GetIndex(ArrayReader reader)
    {
        var left = 0;
        var right = reader.Length() - 1;

        while (left < right)
        {
            // length is (right - left + 1)
            var (mid, rem) = int.DivRem(left + right, 2);
            // even length (rem = 1): [left..mid] vs [mid + 1..right]
            // odd  length (rem = 0): [left..mid] vs [mid    ..right]
            var compareRes = reader.CompareSub(left, mid, mid + rem, right);

            if (compareRes < 0)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}