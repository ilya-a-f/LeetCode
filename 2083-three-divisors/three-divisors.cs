public class Solution
{
    public bool IsThree(int n) => Enumerable.Range(1, n).Count(m => n % m == 0) == 3;
}