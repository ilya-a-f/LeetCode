public class Solution
{
    public long ColoredCells(int n)
    {
        return 1L + (n - 1) * (8 + (n - 2) * 4L) / 2;
    }
}