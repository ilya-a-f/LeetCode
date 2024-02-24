public class Solution
{
    int abs = 0;
    int late = 0;

    public bool CheckRecord(string s) =>
        s.All(c => (c == 'A' ? abs += 1 : 0) < 2) &&
        s.All(c => (c == 'L' ? late += 1 : late = 0) < 3);
}