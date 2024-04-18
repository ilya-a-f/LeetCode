public class Solution
{
    public int CountCharacters(string[] words, string chars)
    {
        var char_count = CountCharacters(chars);
        var result = 0;

        foreach (var word in words)
        {
            var word_count = CountCharacters(word);
            var good = true;

            for (var i = 0; i <= 'z' - 'a'; i++)
                good &= word_count[i] <= char_count[i];
            
            if (good)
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