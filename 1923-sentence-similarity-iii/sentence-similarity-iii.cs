public class Solution
{
    public bool AreSentencesSimilar(string sentence1, string sentence2)
    {
        var a = sentence1.Split();
        var b = sentence2.Split();
        var min = Math.Min(a.Length, b.Length);
        var prefix = CommonPrefix();
        Array.Reverse(a);
        Array.Reverse(b);
        var suffix = CommonPrefix();
        return prefix + suffix >= min;

        int CommonPrefix()
        {
            var i = 0;

            while (i < min && a[i] == b[i])
                i += 1;

            return i;
        }
    }
}