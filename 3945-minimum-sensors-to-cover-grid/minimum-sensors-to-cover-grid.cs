public class Solution
{
    public int MinSensors(int n, int m, int k)
    {
        var r = 2 * k + 1;
        var x = (n + r - 1) / r;
        var y = (m + r - 1) / r;
        return x * y;                
    }
}