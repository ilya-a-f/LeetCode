public class Solution
{
    public int LargestAltitude(int[] gain)
    {
        var altitude = 0;
        return gain.Prepend(0).Max(delta => altitude += delta);
    }
}