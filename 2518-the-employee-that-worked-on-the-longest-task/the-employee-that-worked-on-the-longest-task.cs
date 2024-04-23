public class Solution
{
    public int HardestWorker(int n, int[][] logs) => logs
        .Prepend([0, 0])
        .Zip(logs)
        .MaxBy(p => (p.Second[1] - p.First[1], -p.Second[0]))
        .Second[0];
}