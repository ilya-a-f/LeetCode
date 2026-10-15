public class Vector2D
{
    bool? hasNext = null;

    IEnumerator<int> enumerator;

    public Vector2D(int[][] vec)
    {
        var query = 
            from row in vec
            from col in row
            select col;

        enumerator = query.GetEnumerator();
    }

    public int Next()
    {
        if (HasNext())
        {
            hasNext = null;
            return enumerator.Current;
        }

        throw new InvalidOperationException();
    }

    public bool HasNext() => hasNext ??= enumerator.MoveNext();
}