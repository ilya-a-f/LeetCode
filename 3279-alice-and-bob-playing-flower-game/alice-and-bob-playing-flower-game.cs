public class Solution
{
    public long FlowerGame(int n, int m)
    {
        var nOdd = (n + 1) / 2;
        var mOdd = (m + 1) / 2;
        var nEven = n / 2;
        var mEven = m / 2;
        return 1L * nOdd * mEven + 1L * mOdd * nEven;
    }
}