public class Solution
{
    public int LargestAltitude(int[] gain, int alt = 0) =>
        Math.Max(0, gain.Max(g => alt += g));
}