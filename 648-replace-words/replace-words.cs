public class Solution
{
    public string ReplaceWords(IList<string> dictionary, string sentence)
    {
        var roots = dictionary.ToHashSet();
        var replaced = sentence.Split().Select(Replace);
        return new StringBuilder().AppendJoin(' ', replaced).ToString();

        string Replace(string word)
        {
            for (var i = 1; i <= word.Length; i++)
            {
                var root = word[..i];

                if (roots.Contains(root))
                    return root;
            }

            return word;
        }
    }
}