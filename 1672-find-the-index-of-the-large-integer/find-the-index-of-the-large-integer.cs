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

            if (reader.CompareSub(l, r, x, y) < 0)
                l = r + 1;
            else
                y = r;
        }

        return l;
    }
}