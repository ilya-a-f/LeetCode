public class Solution
{
    public int FindCenter(int[][] edges)
    {
        var a = edges[0];
        var b = edges[1];

        if (a[0] == b[0] || a[0] == b[1])
        {
            return a[0];
        }
        else
        {
            return a[1];
        }
    }
}