public class ZigzagIterator
{
    IList<int> v1;
    IList<int> v2;

    int index1 = 0;
    int index2 = 0;
    bool isFirst = false;

    public ZigzagIterator(IList<int> v1, IList<int> v2)
    {
        this.v1 = v1;
        this.v2 = v2;
    }

    public bool HasNext()
    {
        return index1 < v1.Count || index2 < v2.Count;        
    }

    public int Next()
    {
        isFirst = !isFirst;

        if (isFirst && index1 < v1.Count)
        {
            return v1[index1++];
        }

        if (!isFirst && index2 < v2.Count)
        {
            return v2[index2++];
        }

        if (index1 < v1.Count)
            return v1[index1++];
        else
            return v2[index2++];
    }
}