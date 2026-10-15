public class Vector2D
{
    bool? hasNext = null;

    IEnumerator<int> enumerator;

    public Vector2D(int[][] vec)
    {
        enumerator = Enumerate(vec).GetEnumerator();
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

    IEnumerable<int> Enumerate(int[][] vec)
    {
        foreach (var row in vec)
        foreach (var col in row)
            yield return col;
    }
}