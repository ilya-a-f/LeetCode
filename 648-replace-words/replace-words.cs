public class Solution
{
    public string ReplaceWords(IList<string> dictionary, string sentence)
    {
        var hash = dictionary.ToHashSet();
        var replaced = sentence.Split().Select(Replace);
        return new StringBuilder().AppendJoin(' ', replaced).ToString();

        string Replace(string word)
        {
            for (var i = 1; i <= word.Length; i++)
                if (hash.Contains(word[..i]))
                    return word[..i];

            return word;
        }
    }
}