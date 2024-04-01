public class Solution
{
    public bool CheckZeroOnes(string s)
    {
        var last = '\0';
        var longestOnes = 0;
        var currentOnes = 0;
        var longestZeroes = 0;
        var currentZeroes = 0;

        foreach (var c in s)
        {
            currentOnes = c == '1' ? currentOnes + 1 : 0;
            currentZeroes = c == '0' ? currentZeroes + 1 : 0;

            longestOnes = Math.Max(longestOnes, currentOnes);
            longestZeroes = Math.Max(longestZeroes, currentZeroes);
        }

        return longestOnes > longestZeroes;
    }
}