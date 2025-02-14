public class Solution
{
    public int MaxStudentsOnBench(int[][] students) => students
        .GroupBy(s => s[1], s => s[0])
        .Select(gr => gr.Distinct().Count())
        .DefaultIfEmpty(0)
        .Max();
}