class Solution
{
    public int GetIndex(ArrayReader reader)
    {
        var left = 0;
        var right = reader.Length() - 1;

        while (left < right)
        {
            var (mid, rem) = int.DivRem(left + right, 2);
            var compareRes = reader.CompareSub(left, mid, mid + rem, right);

            if (compareRes < 0)
                left = mid + rem;
            else
                right = mid;
        }

        return left;
    }
}