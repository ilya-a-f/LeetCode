public class Solution
{
    public int HammingWeight(uint n) =>
        Enumerable.Range(0, sizeof(uint) * 8)
            .Count(i => (n >> i & 1) == 1);
}