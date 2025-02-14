public class Solution
{
    public int MaxStudentsOnBench(int[][] students) => students
        .GroupBy(s => s[1])
        .Select(gr => gr.DistinctBy(s => s[0]).Count())
        .DefaultIfEmpty(0)
        .Max();
}