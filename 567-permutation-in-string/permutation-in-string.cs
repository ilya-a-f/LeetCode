public class Solution
{
    const int size = 'z' - 'a' + 1;

    public bool CheckInclusion(string s1, string s2)
    {
        var freq = new int[size];

        foreach (var c in s1)
            freq[c - 'a'] += 1;

        for (var i = 0; i < s2.Length; i++)
        {
            freq[s2[i] - 'a'] -= 1;

            if (i - s1.Length >= 0)
                freq[s2[i - s1.Length] - 'a'] += 1;
            
            if (i + 1 >= s1.Length && freq.All(p => p == 0))
            {                
                return true;
            }
        }

        return false;
    }
}