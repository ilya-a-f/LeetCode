public class Solution
{
    public int AlternateDigitSum(int n)
    {
        var result = 0;
        var s = n.ToString();

        for (var i = 0; i < s.Length; i++)
            result += i % 2 == 0 ? s[i] - '0' : '0' - s[i];

        return result;
    }
}