public class Solution
{
    public int CountCharacters(string[] words, string chars)
    {
        var result = 0;
        var char_count = Count(chars);

        foreach (var word in words)
        {
            var word_count = Count(word);
            var is_good = true;

            for (var i = 0; i <= 'z' - 'a'; i++)
                is_good &= word_count[i] <= char_count[i];
            
            if (is_good)
                result += word.Length;
        }

        return result;
    } 

    public int[] Count(string s)
    {
        var count = new int['z' - 'a' + 1];

        foreach (var c in s)
            count[c - 'a'] += 1;

        return count;
    }
}