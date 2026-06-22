public class Solution
{
    public int LargestAltitude(int[] gain)
    {
        var altitude = 0;
        return Math.Max(0, gain.Max(delta => altitude += delta));
    }
}