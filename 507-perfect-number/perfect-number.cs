public class Solution
{
    public bool CheckPerfectNumber(int num) => num ==
        Enumerable.Range(1, num - 1).Sum(i => (num % i == 0) ? i : 0);
}