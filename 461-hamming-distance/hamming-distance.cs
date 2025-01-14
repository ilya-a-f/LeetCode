public class Solution
{
    public int HammingDistance(int x, int y) => (x | y) == 0 ? 0 :
        HammingDistance(x >>> 1, y >>> 1) + ((x & 1) ^ (y & 1));
}