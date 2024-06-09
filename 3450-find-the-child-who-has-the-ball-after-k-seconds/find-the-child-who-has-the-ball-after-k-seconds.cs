public class Solution
{
    public int NumberOfChild(int n, int k)
    {
        k %= --n * 2;

        var i = 0;

        while (i < n && k --> 0)
            i++;

        while (i > 0 && k --> 0)
            i--;

        return i;
    }
}