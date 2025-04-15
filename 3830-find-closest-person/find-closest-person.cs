public class Solution
{
    public int FindClosest(int x, int y, int z)
    {
        var d1 = Math.Abs(z - x);
        var d2 = Math.Abs(z - y);

        return (d1 - d2) switch
        {
              0 => 0,
            < 0 => 1,
            > 0 => 2,
        };
    }
}