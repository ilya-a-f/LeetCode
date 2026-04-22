using Vector = System.Collections.Generic.IList<int>;

public class ZigzagIterator
{
    Queue<(Vector, int index)> queue = new();

    public ZigzagIterator(params Vector[] vectors)
    {
        foreach (var vector in vectors)
            TryEnqueue(vector, 0);
    }

    public bool HasNext() => queue.Count > 0;

    public int Next()
    {
        var (vector, index) = queue.Dequeue();
        TryEnqueue(vector, index + 1);
        return vector[index];
    }

    private void TryEnqueue(Vector vector, int index)
    {
        if (index < vector.Count)
            queue.Enqueue((vector, index));
    }
}