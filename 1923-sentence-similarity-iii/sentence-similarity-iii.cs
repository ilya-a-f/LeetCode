public class Solution
{
    public bool AreSentencesSimilar(string sentence1, string sentence2)
    {
        var a = sentence1.Split();
        var b = sentence2.Split();
        var m = Math.Min(a.Length, b.Length);

        // common prefix length
        var i = 0;
        while (i < m && a[i] == b[i])
            i += 1;

        // common suffix length
        var j = 0;
        while (j < m && a[^(j + 1)] == b[^(j + 1)])
            j += 1;

        return i + j >= m;
    }
}