public class Solution
{
    public int MinFlips(string target)
    {
        var result = 0;

        foreach (var c in target)
        {
            result += (c - '0') ^ result & 1;
        }

        return result;
    }
}