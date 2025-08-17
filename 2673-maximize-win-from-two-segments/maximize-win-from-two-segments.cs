public class Solution
{
    public int MaximizeWin(int[] prizePositions, int k)
    {
        var result = 0;
        var windowFirst = new Window(prizePositions, k);
        var windowSecond = new Window(prizePositions, k);

        while (windowFirst.ShiftRight(limit: prizePositions.Length))
        {
            while (windowSecond.ShiftRight(limit: windowFirst.Beg));

            result = Math.Max(result, windowFirst.CurPrize + windowSecond.MaxPrize);
        }

        return result;        
    }
}

public class Window(int[] prizePositions, int k)
{
    public int Beg { get; private set; }
    public int End { get; private set; }
    public int MaxPrize { get; private set; }
    public int CurPrize => End - Beg;

    public bool ShiftRight(int limit)
    {
        if (End >= limit)
            return false;

        var maxBeg = prizePositions[End++];
        while (maxBeg > prizePositions[Beg] + k)
            Beg += 1;

        MaxPrize = Math.Max(CurPrize, MaxPrize);
        return true;
    }
}