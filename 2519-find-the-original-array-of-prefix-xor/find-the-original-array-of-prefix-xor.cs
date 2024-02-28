public class Solution
{
    public int[] FindArray(int[] pref)
    {
        var xor = 0;

        foreach (ref int p in pref.AsSpan())
        {
            p ^= xor;
            xor ^= p;
        }

        return pref;
    }
}