public class Vector2D
{
    bool? hasNext = null;

    IEnumerator<int> enumerator;

    public Vector2D(int[][] vec)
    {
        enumerator = Flatten(vec).GetEnumerator();

        static IEnumerable<int> Flatten(int[][] vec)
        {
            foreach (var row in vec)
            foreach (var col in row)
                yield return col;
        }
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