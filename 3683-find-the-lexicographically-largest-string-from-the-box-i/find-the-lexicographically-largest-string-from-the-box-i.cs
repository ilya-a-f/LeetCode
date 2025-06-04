public class Solution
{
    public string AnswerString(string word, int numFriends)
    {
        if (numFriends == 1)
            return word;

        var span = word.AsSpan();
        var result = span.Slice(0, 0);
        var maxLen = word.Length - numFriends + 1;

        for (var i = 0; i < word.Length; i++)
        {
            var len = Math.Min(maxLen, word.Length - i);
            var cur = span.Slice(i, len);

            if (result.CompareTo(cur, StringComparison.Ordinal) < 0)
                result = cur;
        }

        return new string(result);
    }
}