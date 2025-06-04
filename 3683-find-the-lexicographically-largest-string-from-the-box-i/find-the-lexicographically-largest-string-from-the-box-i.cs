public class Solution
{
    public string AnswerString(string word, int numFriends)
    {
        if (numFriends == 1)
            return word;

        var resStart = 0;
        var maxLen = word.Length - numFriends + 1;

        for (var curStart = 1; curStart < word.Length; curStart++)
        for (var i = 0; i < maxLen && curStart + i < word.Length; i++)
        {
            var resChar = word[resStart + i];
            var curChar = word[curStart + i];

            if (resChar != curChar)
            {
                if (resChar < curChar)
                    resStart = curStart;

                break;
            }
        }
        
        var resLen = Math.Min(maxLen, word.Length - resStart);
        return word.Substring(resStart, resLen);
    }
}