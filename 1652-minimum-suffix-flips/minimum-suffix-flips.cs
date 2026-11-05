public class Solution
{
    public int MinFlips(string target)
    {
        var flips = 0;

        foreach (var c in target)
            flips += (c ^ flips) & 1;

        return flips;
    }
}