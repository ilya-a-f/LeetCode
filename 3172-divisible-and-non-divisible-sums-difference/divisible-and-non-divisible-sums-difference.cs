public class Solution
{
    public int DifferenceOfSums(int n, int m) =>
        (n * (n + 1) / 2) - (m * (2 + (n / m - 1))) * (n / m);
}