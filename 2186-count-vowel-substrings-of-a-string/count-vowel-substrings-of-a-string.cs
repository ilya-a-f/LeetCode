public class Solution
{
    public int CountVowelSubstrings(string word)
    {
        var result = 0;
        var vowels = "aeiou";
        var seen = new HashSet<char>();

        for (var i = 0; i < word.Length; i++)
        {
            for (var j = i; j < word.Length; j++)
            {
                if (!vowels.Contains(word[j]))
                    break;

                seen.Add(word[j]);

                if (vowels.Length == seen.Count)
                    result += 1;
            }

            seen.Clear();
        }

        return result;
    }
}