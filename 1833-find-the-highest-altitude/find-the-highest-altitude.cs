public class Solution
{
    public int LargestAltitude(int[] gain, int alt = 0) =>
        gain.Prepend(alt).Max(g => alt += g);
}