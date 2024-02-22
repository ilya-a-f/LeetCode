public class Solution
{
    public int HammingDistance(int x, int y) => int.PopCount(x ^ y);
}