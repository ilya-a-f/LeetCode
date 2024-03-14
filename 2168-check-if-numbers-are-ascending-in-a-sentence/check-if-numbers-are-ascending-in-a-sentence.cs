public class Solution
{
    int prev = 0;

    public bool AreNumbersAscending(string s) => s
        .Split()
        .Where(w => char.IsDigit(w, 0))
        .Select(int.Parse)
        .All(n => prev < (prev = n));
}