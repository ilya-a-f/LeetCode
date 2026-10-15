public class Vector2D
{
    int index;
    int[] elems;

    public Vector2D(int[][] vec)
    {
        this.elems = vec.SelectMany(row => row).ToArray();
    }

    public int Next() => elems[index++];

    public bool HasNext() => index < elems.Length;
}