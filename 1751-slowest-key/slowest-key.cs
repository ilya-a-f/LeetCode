public class Solution
{
    public char SlowestKey(int[] releaseTimes, string keysPressed) => keysPressed
        .Select((key, i) => (key, i))
        .MaxBy(p =>
        (
            releaseTimes[p.i] - (p.i == 0 ? 0 : releaseTimes[p.i - 1]), p.key
        )).key;
}