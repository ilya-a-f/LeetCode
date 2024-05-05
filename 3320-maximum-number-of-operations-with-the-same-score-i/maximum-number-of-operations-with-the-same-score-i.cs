public class Solution
{
    public int MaxOperations(int[] a) =>
        a.Chunk(2).TakeWhile(c => c.Length == 2 && c[0] + c[1] == a[0] + a[1]).Count();
}