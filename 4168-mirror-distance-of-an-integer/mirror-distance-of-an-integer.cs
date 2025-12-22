public class Solution
{
    public int MirrorDistance(int n) =>
        Math.Abs(n - Reverse(n));

    int Reverse(int n)
    {
        var reverse = 0;

        while (n > 0)
        {
            (n, var d) = int.DivRem(n, 10);
            reverse = reverse * 10 + d;
        }

        return reverse;
    }
}