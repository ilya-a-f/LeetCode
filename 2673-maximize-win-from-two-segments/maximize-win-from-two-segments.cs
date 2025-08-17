public class Solution
{
    public int MaximizeWin(int[] prizePositions, int k)
    {
        var result = 0;
        var windowFirst = new Window(prizePositions, k);
        var windowSecond = new Window(prizePositions, k);

        while (windowFirst.Shift(limit: prizePositions.Length))
        {
            while (windowSecond.Shift(limit: windowFirst.Left));

            result = Math.Max(result, windowFirst.CurPrize + windowSecond.MaxPrize);
        }

        return result;
    }

    record Window(int[] prizePositions, int k)
    {
        public int Left { get; private set; }
        public int Right { get; private set; }
        public int MaxPrize { get; private set; }
        public int CurPrize => Right - Left;

        public bool Shift(int limit)
        {
            if (Right >= limit)
                return false;

            while (prizePositions[Left] + k < prizePositions[Right])
                Left += 1;

            Right += 1;
            MaxPrize = Math.Max(CurPrize, MaxPrize);
            return true;
        }
    }
}