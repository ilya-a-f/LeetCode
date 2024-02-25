public class Solution
{
    public int FindContentChildren(int[] children, int[] cookies)
    {
        Array.Sort(children);
        Array.Sort(cookies);

        var child = 0;

        foreach (var cookie in cookies)
        {
            if (child < children.Length && children[child] <= cookie)
            {
                child += 1;
            }
        }

        return child;
    }
}