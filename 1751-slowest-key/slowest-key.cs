public class Solution
{
    public char SlowestKey(int[] releaseTimes, string keysPressed) =>
    (
        from i in Enumerable.Range(0, keysPressed.Length)
        let key = keysPressed[i]
        let duration = releaseTimes[i] - releaseTimes.ElementAtOrDefault(i - 1)
        orderby duration descending, key descending
        select key
    ).First();
}