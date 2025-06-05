public class Solution
{
    public string SmallestEquivalentString(string s1, string s2, string baseStr)
    {
        var letters = new char['z' + 1];
        var buffer = new StringBuilder();

        for (var i = 0; i < s1.Length; i++)
            Union(s1[i], s2[i]);

        foreach (var chr in baseStr)
            buffer.Append(Find(chr));

        return buffer.ToString();

        void Union(char a, char b)
        {
            a = Find(a);
            b = Find(b);

            if (a < b)
                letters[b] = a;

            if (a > b)
                letters[a] = b;
        }

        char Find(char c)
        {
            var root = c;

            while (0 != letters[root])
                root = letters[root];
            
            while (c != root)
                (letters[c], c) = (root, letters[c]);

            return root;
        }
    }
}