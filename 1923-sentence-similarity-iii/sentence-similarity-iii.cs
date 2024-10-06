public class Solution
{
    public bool AreSentencesSimilar(string sentence1, string sentence2)
    {
        var a = sentence1.Split();
        var b = sentence2.Split();
        var min = Math.Min(a.Length, b.Length);
        return CommonPrefix() + CommonSuffix() >= min;

        int CommonPrefix()
        {
            var i = 0;

            while (i < min && a[i] == b[i])
                i += 1;

            return i;
        }

        int CommonSuffix()
        {
            var j = 1;

            while (j <= min && a[^j] == b[^j])
                j += 1;

            return j - 1;
        }
    }
}