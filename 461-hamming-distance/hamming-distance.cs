public class Solution
{
    public int HammingDistance(int x, int y, int dist = 0) =>
        x == 0 && y == 0 ? dist : (x & 1, y & 1) switch
        {
            (1, 0) => HammingDistance(x >>> 1, y >>> 1, dist + 1),
            (0, 1) => HammingDistance(x >>> 1, y >>> 1, dist + 1),
                 _ => HammingDistance(x >>> 1, y >>> 1, dist),
        };
}