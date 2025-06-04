public class Solution
{
    public string AnswerString(string word, int numFriends)
    {
        if (numFriends == 1)
            return word;

        var maxLen = word.Length - numFriends + 1;
        var result = 0;

        for (var i = 0; i < word.Length; i++)
        for (var j = 0; j < maxLen && i + j < word.Length; j++)
        {
            //Console.WriteLine($"i={i} j={j} maxLen={maxLen}");
            //Console.WriteLine($"result={string.Concat(word.Skip(result).Take(maxLen))}");
            //Console.WriteLine($"current={word.Substring(i, j + 1)}");
            if (word[i + j] > word[result + j])
            {
                //Console.WriteLine("NEW RESULT");
                result = i;
                break;
            }

            if (word[i + j] < word[result + j])
                break;
        }

        return string.Concat(word.Skip(result).Take(maxLen));
    }
}