public class Solution
{
    int abs = 0;
    int late = 0;

    public bool CheckRecord(string s) =>
        s.All(c => (abs = c == 'A' ? abs + 1 : abs) < 2) &&
        s.All(c => (late = c == 'L' ? late + 1 : 0) < 3);
}