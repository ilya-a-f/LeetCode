public class Vector2D
{
    bool? hasNext = null;
    IEnumerator<int> cols;
    IEnumerator<int[]> rows;

    public Vector2D(int[][] vec)
    {
        this.rows = vec.AsEnumerable().GetEnumerator();
    }

    public bool MoveNext()
    {
        hasNext = null;

        while (cols == null || !cols.MoveNext())
        {
            if (!rows.MoveNext())
                return false;

            cols = rows.Current.AsEnumerable().GetEnumerator();
        }

        return true;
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

    public bool HasNext() => hasNext ??= MoveNext();
}