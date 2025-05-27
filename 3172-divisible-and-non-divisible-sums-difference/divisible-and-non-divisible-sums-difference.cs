public class Solution
{
    public int DifferenceOfSums(int n, int m) =>
        (n * (n + 1) / 2) - (2 * m + m * (n / m - 1)) * (n / m);
}