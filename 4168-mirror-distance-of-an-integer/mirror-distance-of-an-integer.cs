public class Solution
{
    public int MirrorDistance(int n)
    {
        var reverse = 0;

        for (var tmp = n; tmp > 0; tmp /= 10)
            reverse = reverse * 10 + tmp % 10;

        return Math.Abs(n - reverse);
    }
}