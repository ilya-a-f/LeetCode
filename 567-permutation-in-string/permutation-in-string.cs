public class Solution
{
    public bool CheckInclusion(string s1, string s2)
    {
        var letters = 0;
        var freq1 = new int['z' - 'a' + 1];
        var freq2 = new int['z' - 'a' + 1];

        foreach (var c in s1)
            if (freq1[c - 'a']++ == 0)
                letters += 1;

        Console.WriteLine(letters);

        for (var i = 0; i < s2.Length; i++)
        {
            if (++freq2[s2[i] - 'a'] == freq1[s2[i] - 'a'])
                letters -= 1;

            if (i - s1.Length >= 0 &&
                s2[i - s1.Length] is char c &&
                freq2[c - 'a']-- == freq1[c - 'a'])
                letters += 1;

            //Console.WriteLine($"i={i} {s2[i]} a={freq['a']} b={freq['b']} c={freq['c']} letters={letters} check={i + 1 >= s1.Length}");

            if (i + 1 >= s1.Length && letters == 0)
                return true;
        }

        return false;
    }
}