public class Solution
{
    public int CountCharacters(string[] words, string chars)
    {
        var char_count = CountCharacters(chars);
        var result = 0;

        foreach (var word in words)
        {
            var word_count = CountCharacters(word);
            if (word_count.Zip(char_count).All(p => p.First <= p.Second))
                result += word.Length;
        }

        return result;
    } 

    public int[] CountCharacters(string s)
    {
        var counter = new int['z' - 'a' + 1];

        foreach (var c in s)
            counter[c - 'a'] += 1;

        return counter;
    }
}