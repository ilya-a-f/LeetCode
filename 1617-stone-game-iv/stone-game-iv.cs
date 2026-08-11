public class Solution
{
    static BitArray results = CalcResults(maxN: 100_000);

    public bool WinnerSquareGame(int n) => results[n];

    public static BitArray CalcResults(int maxN)
    {
        var arr = new BitArray(maxN + 1);

        for (var i = 1; i <= maxN; i++)
        for (var j = 1; j * j <= i; j++)
        {
            if (arr[i - j * j] == false)
            {
                arr[i] = true;
                break;
            }
        }

        return arr;
    }
}