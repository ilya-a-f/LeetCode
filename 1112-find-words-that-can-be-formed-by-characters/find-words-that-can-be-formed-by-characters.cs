public class Solution
{
    public int CountCharacters(string[] words, string chars)
    {
        var result = 0;
        var charsCount = Count(chars);

        foreach (var word in words)
        {
            var isGood = true;
            var wordCount = Count(word);

            for (var i = 0; isGood && i <= 'z' - 'a'; i++)
                isGood &= wordCount[i] <= charsCount[i];
            
            result += isGood ? word.Length : 0;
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