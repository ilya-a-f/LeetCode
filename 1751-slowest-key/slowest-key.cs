public class Solution
{
    public char SlowestKey(int[] releaseTimes, string keysPressed) =>
    (
        from i in Enumerable.Range(0, keysPressed.Length)
        let pressed = i != 0 ? releaseTimes[i - 1] : 0
        let duration = releaseTimes[i] - pressed
        orderby duration descending, keysPressed[i] descending
        select keysPressed[i]
    ).First();
}