public class Solution
{
    int start = 0;

    public int LargestAltitude(int[] gain) =>
        gain.Prepend(start).Max(alt => start += alt);
}