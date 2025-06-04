public class Solution
{
    public string AnswerString(string word, int numFriends)
    {
        if (numFriends == 1)
            return word;

        var result = "";
        var maxLen = word.Length - numFriends + 1;

        for (var i = 0; i < word.Length; i++)
        {
            var len = Math.Min(maxLen, word.Length - i);
            var cur = word.Substring(i, len);

            if (string.Compare(result, cur, StringComparison.Ordinal) < 0)
                result = cur;
        }

        return new string(result);
    }
}