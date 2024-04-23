public class Solution
{
    public int HardestWorker(int n, int[][] logs) => logs
        .Prepend([0, 0])
        .Zip(logs)
        .MaxBy(p => (p.Item2[1] - p.Item1[1], -p.Item2[0]))
        .Item2[0];
}