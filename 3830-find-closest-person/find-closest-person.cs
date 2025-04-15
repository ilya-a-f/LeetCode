public class Solution
{
    public int FindClosest(int x, int y, int z)
    {
        var dist1 = Math.Abs(z - x);
        var dist2 = Math.Abs(z - y);

        return (dist1 - dist2) switch
        {
              0 => 0,
            < 0 => 1,
            > 0 => 2,
        };
    }
}