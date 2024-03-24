public class Solution
{
    public bool AreAlmostEqual(string s1, string s2)
    {
        var letters = new int['z' - 'a' + 1];
        var diff = 0;
        
        foreach(var (a, b) in s1.Zip(s2))
        {
            letters[a - 'a']++;
            letters[b - 'a']--;
            if (a != b)
                diff++;
        }

        return diff == 0 || diff == 2 && letters.All(l => l == 0);
    }
}