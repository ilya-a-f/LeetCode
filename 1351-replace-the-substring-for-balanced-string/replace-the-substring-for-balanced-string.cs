public class Solution
{
    public int BalancedString(string s)
    {
        var result = int.MaxValue;
        var freq = new int['Z' + 1];
        foreach (var c in s)
            freq[c] += 1;
        
        if (Valid())
            return 0;

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            freq[s[end]] -= 1;
            
            while (Valid() && beg <= end)
            {
                result = Math.Min(result, end - beg + 1);
                freq[s[beg]] += 1;
                beg += 1;
            }
        }

        return result;

        bool Valid() =>
            freq['Q'] <= s.Length / 4 &&
            freq['W'] <= s.Length / 4 &&
            freq['E'] <= s.Length / 4 &&
            freq['R'] <= s.Length / 4;
    }
}