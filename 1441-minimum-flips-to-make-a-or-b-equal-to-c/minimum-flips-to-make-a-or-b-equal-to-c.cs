public class Solution
{
    public int MinFlips(int a, int b, int c) =>
        Enumerable.Range(0, 8 * sizeof(int))
            .Sum(i => (a >> i & 1, b >> i & 1, c >> i & 1) switch
            {
                (0, 0, 0) => 0,
                (0, 0, 1) => 1,
                (0, 1, 0) => 1,
                (0, 1, 1) => 0,
                (1, 0, 0) => 1,
                (1, 0, 1) => 0,
                (1, 1, 0) => 2,
                (1, 1, 1) => 0,
            });
}