public class Solution
{
    public string ReplaceWords(IList<string> dictionary, string sentence)
    {
        var roots = dictionary.ToHashSet();
        var replaced = sentence.Split().Select(Replace);
        return string.Join(' ', replaced);

        string Replace(string word)
        {
            var prefix = string.Empty;
            
            foreach (var c in word)
            {
                prefix += c;

                if (roots.Contains(prefix))
                    return prefix;
            }

            return word;
        }
    }
}