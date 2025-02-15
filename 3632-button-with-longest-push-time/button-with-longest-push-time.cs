public class Solution
{
    public int ButtonWithLongestTime(int[][] events, int time = 0) =>
        events.Min(e => (time - (time = e[1]), e[0])).Item2;
}