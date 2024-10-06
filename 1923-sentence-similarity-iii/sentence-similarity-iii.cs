public class Solution
{
    public bool AreSentencesSimilar(string sentence1, string sentence2)
    {
        var a = sentence1.Split();
        var b = sentence2.Split();
        var prefix = 0;
        var suffix = 0;
        var min = Math.Min(a.Length, b.Length);

        while (prefix < min && a[prefix] == b[prefix])
            prefix += 1;

        while (suffix < min && a[^(suffix + 1)] == b[^(suffix + 1)])
            suffix += 1;

        return prefix + suffix >= min;
    }
}