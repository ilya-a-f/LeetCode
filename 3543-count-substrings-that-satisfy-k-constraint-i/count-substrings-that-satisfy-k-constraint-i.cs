public class Solution
{
    public int CountKConstraintSubstrings(string s, int k)
    {
        var result = 0;
        var number0 = 0;
        var number1 = 0;

        for (var i = 0; i < s.Length; i++, number0 = 0, number1 = 0)
        for (var j = i; j < s.Length; j++)
        {
            number0 += s[j] == '0' ? 1 : 0;
            number1 += s[j] == '1' ? 1 : 0;
            result += number0 <= k || number1 <= k ? 1 : 0;
        }

        return result;        
    }
}