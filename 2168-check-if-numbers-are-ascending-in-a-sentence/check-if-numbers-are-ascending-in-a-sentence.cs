public class Solution
{
    public bool AreNumbersAscending(string s)
    {
        var prev = 0;
        return s
            .Split()
            .Where(w => char.IsDigit(w, 0))
            .Select(int.Parse)
            .All(n => prev < (prev = n));
    }
}