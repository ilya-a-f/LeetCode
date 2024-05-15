public class Solution
{
    Dictionary<int, bool> memo = new();

    public bool DivisorGame(int n) =>
        memo.ContainsKey(n) ? memo[n] : 
        memo[n] = Enumerable.Range(1, n - 1)
            .Any(x => n % x == 0 && !DivisorGame(n - x));
}