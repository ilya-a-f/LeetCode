public class Solution
{
    public int[] FindArray(int[] pref)
    {
        var x = 0;

        foreach (ref var p in pref.AsSpan())
            x ^= p ^= x;

        return pref;
    }
}