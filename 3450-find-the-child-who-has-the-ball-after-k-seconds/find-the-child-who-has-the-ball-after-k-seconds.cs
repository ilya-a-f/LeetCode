public class Solution
{
    public int NumberOfChild(int n, int k)
    {
        var i = 0;
        k %= 2 * (n - 1);

        for (; i < (n - 1) && k --> 0; i++);
        for (; i > 0 && k --> 0; i--);

        return i;
    }
}