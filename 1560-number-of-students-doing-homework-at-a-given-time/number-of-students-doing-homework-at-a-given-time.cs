public class Solution
{
    public int BusyStudent(int[] start, int[] end, int query) =>
        start.Zip(end).Count(p => p.First <= query && query <= p.Second);
}