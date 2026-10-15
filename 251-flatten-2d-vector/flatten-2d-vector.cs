public class Vector2D
{
    bool? hasNext = null;
    IEnumerator<int> cols;
    IEnumerator<int[]> rows;

    public Vector2D(int[][] vec)
    {
        this.rows = vec.AsEnumerable().GetEnumerator();
    }

    public int Next()
    {
        if (HasNext())
        {
            hasNext = null;
            return cols.Current;
        }
        else
            throw new InvalidOperationException();
    }

    public bool HasNext()
    {
        if (hasNext != null)
            return hasNext.Value;

        while (cols == null || !cols.MoveNext())
        {
            if (!rows.MoveNext())
                return (hasNext = false).Value;

            cols = rows.Current.AsEnumerable().GetEnumerator();
        }

        return (hasNext = true).Value;
    }
}