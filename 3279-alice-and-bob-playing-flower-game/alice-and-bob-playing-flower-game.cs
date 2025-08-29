public class Solution
{
    public long FlowerGame(int n, int m)
    {
        var nEven = n / 2L;
        var mEven = m / 2L;
        var nOdd = (n + 1L) / 2;
        var mOdd = (m + 1L) / 2;
        return nOdd * mEven + mOdd * nEven;
    }
}