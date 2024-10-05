public class Solution
{
    const int size = 'z' - 'a' + 1;

    public bool CheckInclusion(string s1, string s2)
    {
        var freq1 = new int[size];
        var freq2 = new int[size];

        foreach (var c in s1)
            freq1[c - 'a'] += 1;

        for (var i = 0; i < s2.Length; i++)
        {
            freq2[s2[i] - 'a'] += 1;

            if (i - s1.Length >= 0)
                freq2[s2[i - s1.Length] - 'a'] -= 1;
            
            if (i + 1 >= s1.Length && freq1.Zip(freq2).All(p => p.First == p.Second))
            {                
                return true;
            }
        }

        return false;
    }
}