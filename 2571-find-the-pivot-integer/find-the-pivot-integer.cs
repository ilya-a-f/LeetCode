public class Solution
{
    public int PivotInteger(int n) =>
        Enumerable.Range(1, n)
            .Where(i => (i + 1) * i == (i + n) * (n - i + 1))
            .FirstOrDefault(-1);
        
}