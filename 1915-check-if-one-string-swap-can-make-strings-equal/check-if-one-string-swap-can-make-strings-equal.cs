public class Solution
{
    public bool AreAlmostEqual(string s1, string s2) =>
        s1.Zip(s2).Where(p => p.First != p.Second).ToArray() switch
        {
            [] => true,
            [var a, var b] => a.First == b.Second && a.Second == b.First,
            _ => false,
        };


        /*
        var letters = new int['z' - 'a' + 1];
        var diff = 0;
        
        foreach(var (a, b) in )
        {
            letters[a - 'a']++;
            letters[b - 'a']--;
            if (a != b)
                diff++;
        }

        return diff == 0 || diff == 2 && letters.All(l => l == 0);
        */
}