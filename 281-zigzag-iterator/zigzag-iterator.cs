public class ZigzagIterator(IList<int> v1, IList<int> v2)
{
    int next1, next2;
    bool first = false;

    public bool HasNext() =>
        next1 < v1.Count || next2 < v2.Count;

    public int Next()
    {
        first = !first;

        if (next1 < v1.Count && next2 < v2.Count)
            return first ? v1[next1++] : v2[next2++];

        return next1 < v1.Count ? v1[next1++] : v2[next2++];
    }
}