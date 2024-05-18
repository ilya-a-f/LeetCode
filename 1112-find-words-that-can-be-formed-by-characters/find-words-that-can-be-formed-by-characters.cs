public class Solution
{
    const int size = 'z' - 'a' + 1;

    public int CountCharacters(string[] words, string chars)
    {
        Span<int> wordCount = stackalloc int[size];
        Span<int> charCount = stackalloc int[size];
        Count(charCount, chars);
        var result = 0;

        foreach (var word in words)
        {
            Count(wordCount, word);
            var isGood = true;

            for (var i = 0; i < size && isGood; i++)
                isGood &= wordCount[i] <= charCount[i];

            result += isGood ? word.Length : 0;
        }

        return result;
    } 

    public void Count(Span<int> count, string s)
    {
        count.Clear();

        foreach (var c in s)
            count[c - 'a'] += 1;
    }
}