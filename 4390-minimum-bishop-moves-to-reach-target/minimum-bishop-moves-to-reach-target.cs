public class Solution
{
    public int MinBishopMoves(int[] source, int[] target)
    {
        var (sr, sc) = (source[0], source[1]);
        var (tr, tc) = (target[0], target[1]);

        if ((sr + sc) % 2 != (tr + tc) % 2)
            return -1;

        if (sr - sc == tr - tc ||
            sr + sc == tr + tc)
            return 1;

        return 2;
    }
}