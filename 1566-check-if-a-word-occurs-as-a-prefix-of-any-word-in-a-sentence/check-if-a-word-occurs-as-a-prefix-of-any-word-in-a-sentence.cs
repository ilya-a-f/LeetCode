public class Solution
{
    public int IsPrefixOfWord(ReadOnlySpan<char> sentence, ReadOnlySpan<char> searchWord)
    {
        var count = sentence.Count(' ');
        Span<Range> ranges = stackalloc Range[count + 1];
        sentence.Split(ranges, ' ');

        for (var index = 0; index <= count; index++)
            if (sentence[ranges[index]].StartsWith(searchWord))
                return index + 1;

        return -1;
    }
}