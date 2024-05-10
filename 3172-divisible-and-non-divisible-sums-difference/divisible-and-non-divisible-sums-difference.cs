public class Solution
{
    public int DifferenceOfSums(int n, int m) =>
        Enumerable.Range(1, n).Sum(i => i % m != 0 ? i : -i);
}