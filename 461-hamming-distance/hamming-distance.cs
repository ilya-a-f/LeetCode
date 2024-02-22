public class Solution
{
    public int HammingDistance(int x, int y) =>
        Enumerable.Range(0, sizeof(int) * 8)
            .Count(i => (x >> i & 1) != (y >> i & 1));
}