public class Solution
{
    public int PassThePillow(int n, int time)
    {
        time %= 2 * (n - 1);
        var i = 1;

        for (; i < n && time --> 0; i++);
        for (; i > 1 && time --> 0; i--);

        return i;
    }
}