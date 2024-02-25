public class Solution
{
    public int FindContentChildren(int[] g, int[] s)
    {
        Array.Sort(g);
        Array.Sort(s);

        var child = 0;

        foreach (var cookie in s)
        {
            if (child < g.Length && g[child] <= cookie)
            {
                child += 1;
            }
        }

        return child;
    }
}