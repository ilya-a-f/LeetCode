public class Solution
{
    public char SlowestKey(int[] releaseTimes, string keysPressed) => keysPressed
        .Zip(releaseTimes, releaseTimes.Prepend(0))
        .OrderByDescending(p => p.Second - p.Third)
        .ThenByDescending(p => p.First)
        .First().First;
}