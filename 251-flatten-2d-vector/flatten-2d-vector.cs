public class Vector2D
{
    bool? hasNext = null;

    IEnumerator<int> enumerator;

    public Vector2D(int[][] vec)
    {
        enumerator = vec.SelectMany(r => r).GetEnumerator();
    }

    public bool HasNext() => hasNext ??= enumerator.MoveNext();

    public int Next()
    {
        if (HasNext())
        {
            hasNext = null;
            return enumerator.Current;
        }

        throw new InvalidOperationException();
    }
}