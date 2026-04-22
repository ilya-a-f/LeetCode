using Vector = System.Collections.Generic.IList<int>;

public class ZigzagIterator
{
    Queue<(Vector, int index)> vectors;

    public ZigzagIterator(Vector v1, Vector v2)
    {
        vectors = new Queue<(Vector, int index)>(2);
        TryEnqueue(v1, 0);
        TryEnqueue(v2, 0);
    }

    private void TryEnqueue(Vector vector, int index)
    {
        if (index < vector.Count)
        {
            vectors.Enqueue((vector, index));
        }
    }

    public bool HasNext() => vectors.Any();

    public int Next()
    {
        var (vector, index) = vectors.Dequeue();
        TryEnqueue(vector, index + 1);
        return vector[index];
    }
}