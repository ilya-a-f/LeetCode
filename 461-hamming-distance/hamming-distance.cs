public class Solution
{
    public int HammingDistance(int x, int y, int dist = 0)
    {
        if (x == 0 && y == 0)
            return dist;

        var diff = (x & 1) ^ (y & 1);
        return HammingDistance(x >>> 1, y >>> 1, dist + diff);
    }
}