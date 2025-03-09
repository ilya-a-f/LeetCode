public class Solution
{
    public int NumKLenSubstrNoRepeats(string s, int k)
    {
        var dict = new Dictionary<char, int>();
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            dict.TryAdd(s[i], 0);
            dict[s[i]] += 1;
            
            if (i - k >= 0 && --dict[s[i - k]] == 0)
                dict.Remove(s[i - k]);
            
            if (i + 1 >= k && dict.Count == k)
                result += 1;           
        }

        return result;        
    }
}