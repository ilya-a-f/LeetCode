public class Solution
{
    public bool IsThree(int n) =>
        Enumerable.Range(1, n).Where(m => n % m == 0).Take(4).Count() == 3;
}