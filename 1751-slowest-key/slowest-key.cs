public class Solution
{
    public char SlowestKey(int[] times, string keys) => keys
        .Select((k, i) => (Key: k, i))
        .MaxBy(p => (times[p.i] - times.ElementAtOrDefault(p.i - 1), p.Key))
        .Key;
}