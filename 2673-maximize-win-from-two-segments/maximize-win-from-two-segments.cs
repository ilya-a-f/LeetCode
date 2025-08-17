public class Solution
{
    public int MaximizeWin(int[] prizePositions, int k)
    {
        var result = 0;
        var windowLeft = new Window(prizePositions, k);
        var windowRight = new Window(prizePositions, k);

        while (windowRight.ShiftRight(limit: prizePositions.Length))
        {
            while (windowLeft.ShiftRight(limit: windowRight.beg));

            result = Math.Max(result, windowLeft.maxSum + windowRight.curSum);
        }

        return result;        
    }
}

public class Window(int[] prizePositions, int k)
{
    public int beg, end;
    public int curSum, maxSum;

    public bool ShiftRight(int limit)
    {
        if (end >= limit)
            return false;

        var maxBeg = prizePositions[end];
        curSum += 1;
        end += 1;

        while (prizePositions[beg] + k < maxBeg)
        {
            beg += 1;
            curSum -= 1;
        }

        maxSum = Math.Max(maxSum, curSum);
        return true;
    }
}