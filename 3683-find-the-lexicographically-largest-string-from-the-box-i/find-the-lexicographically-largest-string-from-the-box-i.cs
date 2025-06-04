public class Solution
{
    public string AnswerString(ReadOnlySpan<char> word, int numFriends)
    {
        if (numFriends == 1)
            return new string(word);

        var result = word.Slice(0, 0);
        var maxLen = word.Length - numFriends + 1;

        for (var i = 0; i < word.Length; i++)
        {
            var len = Math.Min(maxLen, word.Length - i);
            var cur = word.Slice(i, len);

            if (result.CompareTo(cur, StringComparison.Ordinal) < 0)
                result = cur;
        }

        return new string(result);
    }
}