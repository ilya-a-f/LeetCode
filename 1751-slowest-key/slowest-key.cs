public class Solution
{
    public char SlowestKey(int[] releaseTimes, string keysPressed) =>
    (
        from i in Enumerable.Range(0, keysPressed.Length)
        let key = keysPressed[i]
        let released = releaseTimes[i]
        let pressed = i != 0 ? releaseTimes[i - 1] : 0
        let duration = released - pressed
        orderby duration descending, key descending
        select key
    ).First();
}