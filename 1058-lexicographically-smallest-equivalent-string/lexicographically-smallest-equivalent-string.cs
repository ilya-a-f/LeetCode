public class Solution
{
    public string SmallestEquivalentString(string s1, string s2, string baseStr)
    {
        var unionFind = new UnionFind();
        
        for (var i = 0; i < s1.Length; i++)
            unionFind.Union(s1[i], s2[i]);
        
        var buffer = baseStr.ToCharArray();
        for (var i = 0; i < buffer.Length; i++)
            buffer[i] = unionFind.Find(buffer[i]);

        return new string(buffer);
    }
}

public class UnionFind
{    
    char[] letters = new char['z'+ 1];

    public UnionFind()
    {
        for (var i = 'a'; i <= 'z'; i++)
            letters[i] = i;
    }

    public void Union(char a, char b)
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

    public char Find(char c)
    {
        while (c != letters[c])
            c = letters[c];

        return c;
    }
}