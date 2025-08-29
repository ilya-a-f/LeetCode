public class Solution
{
    public long FlowerGame(int n, int m) =>
        1L * (n - n / 2) * (m / 2) + 1L * (m - m / 2) * (n / 2);
}