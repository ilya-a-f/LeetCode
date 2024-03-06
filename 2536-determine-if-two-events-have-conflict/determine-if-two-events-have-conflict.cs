public class Solution
{
    public bool HaveConflict(string[] event1, string[] event2) =>
        TimeOnly.Parse(event1[0]) <= TimeOnly.Parse(event2[1]) &&
        TimeOnly.Parse(event1[1]) >= TimeOnly.Parse(event2[0]);
}