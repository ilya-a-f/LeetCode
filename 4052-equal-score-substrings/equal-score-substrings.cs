public class Solution
{
    public bool ScoreBalance(string s)
    {
        var score = (char c) => c - 'a' + 1;
        var balance = s.Sum(score);
        return s.Any(c => (balance -= 2 * score(c)) == 0);
    }
}