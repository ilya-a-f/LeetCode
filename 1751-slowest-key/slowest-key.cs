public class Solution
{
    public char SlowestKey(int[] releaseTimes, string keysPressed) => keysPressed
        .Zip(releaseTimes, releaseTimes.Prepend(0))
        .Select(p => (key: p.First, duration: p.Second - p.Third))
        .OrderByDescending(p => p.duration)
        .ThenByDescending(p => p.key)
        .First().key;
}