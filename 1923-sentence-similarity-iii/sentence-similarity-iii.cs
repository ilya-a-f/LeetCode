public class Solution
{
    public bool AreSentencesSimilar(string sentence1, string sentence2)
    {
        var words1 = sentence1.Split();
        var words2 = sentence2.Split();
        return Check(words1, words2) || Check(words2, words1);

        bool Check(string[] a, string[] b)
        {
            var prefix = 0;
            var suffix = 0;
            var min = Math.Min(a.Length, b.Length);

            while (prefix < min && words1[prefix] == words2[prefix])
                prefix += 1;

            while (suffix < min && words1[^(suffix + 1)] == words2[^(suffix + 1)])
                suffix += 1;

            return prefix + suffix >= b.Length;
        }
    }
}