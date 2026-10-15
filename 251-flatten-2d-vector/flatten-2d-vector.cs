public class Vector2D
{
    int? current = null;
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
        current = null;

        while (cols == null || !cols.MoveNext())
        {
            if (!rows.MoveNext())
                return (hasNext = false).Value;

            cols = rows.Current.AsEnumerable().GetEnumerator();
        }

        current = cols.Current;
        return true;
    }

    public int Next()
    {
        if (hasNext ?? MoveNext())
        {
            hasNext = null;
            return current.Value;
        }
        else
            throw new InvalidOperationException();

    }

    public bool HasNext() => hasNext ??= MoveNext();
}