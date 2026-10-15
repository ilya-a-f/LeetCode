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

        throw new InvalidOperationException();
    }

    public bool HasNext()
    {
        if (hasNext != null)
            return hasNext.Value;

        while (cols?.MoveNext() != true)
        {
            if (!rows.MoveNext())
                return (hasNext = false).Value;
            else
                cols = rows.Current.AsEnumerable().GetEnumerator();
        }

        return (hasNext = true).Value;
    }
}