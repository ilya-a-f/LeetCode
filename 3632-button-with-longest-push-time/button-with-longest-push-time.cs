public class Solution
{
    public int ButtonWithLongestTime(int[][] events, int time = 0) =>
        events.MinBy(e => (time - (time = e[1]), e[0])).First();
}