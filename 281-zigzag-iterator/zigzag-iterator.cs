public class ZigzagIterator(IList<int> v1, IList<int> v2)
{
    int index1, index2;
    bool isFirst = false;

    public bool HasNext() =>
        index1 < v1.Count || index2 < v2.Count;

    public int Next()
    {
        if (index1 < v1.Count && index2 < v2.Count)
        {
            isFirst = !isFirst;
            return isFirst ? v1[index1++] : v2[index2++];
        }

        return index1 < v1.Count ? v1[index1++] : v2[index2++];
    }
}