public class Solution
{
    public int NumberOfChild(int n, int k)
    {
        var i = 0;

        k %= --n * 2;

        while (i < n && k --> 0)
            i++;

        while (i > 0 && k --> 0)
            i--;

        return i;
    }
}