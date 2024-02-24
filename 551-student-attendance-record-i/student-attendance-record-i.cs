public class Solution
{
    int late = 0;

    public bool CheckRecord(string s) =>
        s.Count(c => c == 'A') < 2 &&
        s.All(c => (c == 'L' ? late += 1 : late = 0) < 3);
}