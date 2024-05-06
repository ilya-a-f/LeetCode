public class Solution
{
    public bool RepeatedSubstringPattern(string s)
    {
        for (var i = 1; i <= s.Length / 2; i++)
        {
            var (div, rem) = int.DivRem(s.Length, i);
            if (rem != 0)
                continue;

            var span = s.AsSpan(0, i);
            var builder = new StringBuilder();
            while (--div >= 0)
                builder.Append(span);            
            
            if (s == builder.ToString())            
                return true;
        }

        return false; 
    }
}