public class Solution
{
    public int[] SumZero(int n) =>
        [..Enumerable.Range(1, n - 1).Append(n * (1 - n) / 2)];
}