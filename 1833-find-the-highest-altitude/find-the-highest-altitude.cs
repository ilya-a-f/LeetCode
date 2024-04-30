public class Solution
{
    public int LargestAltitude(int[] gain, int alt = 0) =>
        gain.Prepend(0).Max(g => alt += g);
}