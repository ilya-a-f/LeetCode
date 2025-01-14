public class Solution
{
    public int HammingDistance(int x, int y, int dist = 0)
    {
        if (x == 0 && y == 0)
            return dist;
        else if (int.IsEvenInteger(x) == int.IsEvenInteger(y))
            return HammingDistance(x >>> 1, y >>> 1, dist);
        else
            return HammingDistance(x >>> 1, y >>> 1, dist + 1);
    }
}