class Solution
{
    public int GetIndex(ArrayReader reader)
    {
        var l = 0;
        var y = reader.Length() - 1;

        while (l < y)
        {
            var r = (l + y) / 2;
            var x = (l + y + 1) / 2;
            var compareRes = reader.CompareSub(l, r, x, y);

            if (compareRes < 0)
                l = r + 1;
            else
                y = r;
        }

        return l;
    }
}