public class Solution
{
    int altitude;

    public int LargestAltitude(int[] gain) =>
        gain.Prepend(altitude = 0).Max(delta => altitude += delta);
}