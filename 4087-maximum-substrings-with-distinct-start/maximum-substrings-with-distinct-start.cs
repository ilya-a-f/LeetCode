public class Solution
{
    public int MaxDistinct(string s)
    {
        var letters = 0;

        foreach (var c in s)
            letters |= 1 << c;

        return int.PopCount(letters);
    }
}