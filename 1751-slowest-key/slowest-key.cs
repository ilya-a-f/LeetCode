public class Solution
{
    public char SlowestKey(int[] releaseTimes, string keysPressed) => keysPressed
        .Select((key, i) => (key, i))
        .MaxBy(p => (releaseTimes[p.i] - releaseTimes.ElementAtOrDefault(p.i - 1), p.key))
        .Item1;
}