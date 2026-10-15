public class Vector2D
{
    bool? hasNext = null;
    IEnumerator<int> enumerator;

    public Vector2D(int[][] vec)
    {
        enumerator = vec.SelectMany(row => row).GetEnumerator();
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

    public bool HasNext()
    {
        while (!hasNext.HasValue)
        {
            hasNext = enumerator.MoveNext();
        }

        return hasNext.Value;
    }
}