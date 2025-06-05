public class Solution
{
    public string SmallestEquivalentString(string s1, string s2, string baseStr)
    {
        var letters = new char['z'+ 1];
        for (var i = 'a'; i <= 'z'; i++)
            letters[i] = i;

        for (var i = 0; i < s1.Length; i++)
            Union(s1[i], s2[i]);

        var buffer = new StringBuilder(baseStr.Length);

        foreach (var chr in baseStr)
            buffer.Append(Find(chr));

        return buffer.ToString();

        void Union(char a, char b)
        {
            a = Find(a);
            b = Find(b);

            if (a == b)
                return;
            else if (a < b)
                letters[b] = a;
            else
                letters[a] = b;
        }

        char Find(char c)
        {
            while (c != letters[c])
                c = letters[c];

            return c;
        }
    }
}