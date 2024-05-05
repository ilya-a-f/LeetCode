public class Solution
{
    public int CountVowelSubstrings(string word)
    {
        var result = 0;
        var vowels = "aeiou";
        var vowelsSeen = new HashSet<char>();

        for (var i = 0; i < word.Length; i++)
        {
            for (var j = i; j < word.Length; j++)
            {
                if (!vowels.Contains(word[j]))
                    break;

                vowelsSeen.Add(word[j]);

                if (vowels.Length == vowelsSeen.Count)
                    result += 1;
            }

            vowelsSeen.Clear();
        }

        return result;
    }
}