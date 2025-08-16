public class Solution
{
    public int MinSensors(int n, int m, int k)
    {
        var d = 2 * k + 1;
        var rows = (n + d - 1) / d;
        var cols = (m + d - 1) / d;
        return rows * cols;
    }
}