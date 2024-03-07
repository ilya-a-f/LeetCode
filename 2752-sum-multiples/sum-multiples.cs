public class Solution
{
    public int SumOfMultiples(int n) =>
        Enumerable.Range(1, n).Where(i => (i % 3) * (i % 5) * (i % 7) == 0).Sum();
}