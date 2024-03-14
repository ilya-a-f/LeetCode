public class Solution
{
    public int MinFlips(int a, int b, int c) =>
        Enumerable.Range(0, sizeof(int) * 8)
            .Sum(i => (a >> i & 1, b >> i & 1, c >> i & 1) switch
            {
                (1, 1, 0) => 2,
                (0, 0, 1) => 1,
                (0, 1, 0) => 1,
                (1, 0, 0) => 1,
                _         => 0,
            });
}