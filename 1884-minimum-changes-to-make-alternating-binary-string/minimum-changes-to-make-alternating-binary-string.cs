public class Solution
{
    public int MinOperations(string s)
    {        
        var min1 = 0;
        var min2 = 0;
        
        for (var i = 0; i < s.Length; i++)
        {
            if (int.IsOddInteger(i))
            {
                min1 += s[i] == '0' ? 1 : 0;
                min2 += s[i] == '1' ? 1 : 0;
            }
            else
            {
                min1 += s[i] == '1' ? 1 : 0;
                min2 += s[i] == '0' ? 1 : 0;
            }
        }

        return Math.Min(min1, min2);
    }
}