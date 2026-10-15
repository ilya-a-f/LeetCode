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
        while (!hasNext.HasValue)
        {
            hasNext = cols?.MoveNext();
            if (hasNext == true)
                break;

            hasNext = rows.MoveNext();
            if (hasNext == false)
                break;

            cols = rows.Current.AsEnumerable().GetEnumerator();
            hasNext = null;
        }

        return hasNext.Value;
    }
}