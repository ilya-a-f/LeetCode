public class Solution
{
    public bool HaveConflict(string[] event1, string[] event2) =>
        TimeOnly.Parse(event1.Last()) >= TimeOnly.Parse(event2.First()) &&
        TimeOnly.Parse(event2.Last()) >= TimeOnly.Parse(event1.First());
}