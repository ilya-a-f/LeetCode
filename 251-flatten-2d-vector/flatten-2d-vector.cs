public class Vector2D
{
    bool? hasNext = null;

    IEnumerator<int> enumerator;

    public Vector2D(int[][] vec)
    {
        enumerator = Flatten(vec).GetEnumerator();

        static IEnumerable<int> Flatten(int[][] vec)
        {
            if (vec == null)
                yield break;

            foreach (var row in vec)
            {
                if (row == null)
                    continue;

                foreach (var val in row)
                    yield return val;
            }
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

    public bool HasNext()
    {
        hasNext ??= enumerator?.MoveNext();

        if (hasNext == false && enumerator != null)
        {
            enumerator.Dispose();
            enumerator = null;
        }

        return hasNext.Value;
    }
}