public class Solution
{
    public int HammingDistance(int x, int y, int dist = 0) =>
        x == 0 && y == 0 ? dist : HammingDistance(x >>> 1, y >>> 1, dist + ((x & 1) ^ (y & 1)));
}