public class Solution
{
    public string AnswerString(string word, int numFriends)
    {
        if (numFriends == 1)
            return word;

        var resultStart = 0;
        var maxLen = word.Length - numFriends + 1;

        for (var start = 1; start < word.Length; start++)
        for (var offset = 0; offset < maxLen; offset++)
        {
            if (start + offset == word.Length)
                break;

            var res = word[resultStart + offset];
            var cur = word[start + offset];

            if (cur > res)
            {
                resultStart = start;
                break;
            }

            if (cur < res)
                break;
        }
        
        var resultLen = Math.Min(maxLen, word.Length - resultStart);
        return word.Substring(resultStart, resultLen);
    }
}