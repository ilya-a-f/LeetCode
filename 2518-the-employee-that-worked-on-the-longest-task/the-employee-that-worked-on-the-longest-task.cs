public class Solution
{
    public int HardestWorker(int n, int[][] logs) => logs
        .Prepend([0, 0])
        .Zip(logs)
        .OrderByDescending(p => p.Second[1] - p.First[1])
        .ThenBy(p => p.Second[0])
        .Select(p => p.Second[0])
        .First();
}