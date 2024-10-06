public class Solution
{
    public bool AreSentencesSimilar(string sentence1, string sentence2)
    {
        var i = 0;
        var j = 0;
        var a = sentence1.Split();
        var b = sentence2.Split();
        var min = Math.Min(a.Length, b.Length);

        while (i < min && a[i] == b[i])
            i += 1;

        while (j < min && a[^(j + 1)] == b[^(j + 1)])
            j += 1;

        return i + j >= min;
    }
}